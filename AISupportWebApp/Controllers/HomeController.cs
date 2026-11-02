using System.Diagnostics;
using AISupportWebApp.Data;
using AISupportWebApp.Models;
using AISupportWebApp.ViewModels;
using AISupportWebApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AISupportWebApp.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly ApplicationDbContext _ticketContext;
        private readonly UserManager<AppUser> _userManager;
        private readonly SearchService _searchService;

        public HomeController(ApplicationDbContext db, UserManager<AppUser> userManager, ILogger<HomeController> logger, SearchService searchService)
        {
            _logger = logger;

            _ticketContext = db;
            _userManager = userManager;
            _searchService = searchService;
        }

        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                // should not happen because controller is [Authorize], but return empty list defensively
                return View(new List<Ticket>());
            }

            var roles = await _userManager.GetRolesAsync(currentUser);
            var isAdmin = roles.Contains("Admin");
            var isAgent = roles.Contains("Agent");
            var isClient = roles.Contains("Client");

            IQueryable<Ticket> query = _ticketContext.Tickets
                .Include(t => t.Category)
                .Include(t => t.Status);

            // If the user is a Client (and not Admin/Agent), show only tickets they created.
            // Admins and Agents see all tickets.
            if (isClient && !isAdmin && !isAgent)
            {
                var username = currentUser.UserName;
                var userId = currentUser.Id;
                query = query.Where(t =>
                    (!string.IsNullOrEmpty(username) && t.CreatedBy == username)
                    || (!string.IsNullOrEmpty(userId) && t.CreatedBy == userId));
            }

            var tickets = await query.ToListAsync();
            return View(tickets);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // DETAILS: now performs an automatic KB search using ticket title when q is not provided
        public async Task<IActionResult> Details(int? id, string? q = null)
        {
            if (id == null) return NotFound();

            var ticket = await _ticketContext.Tickets
                .Include(t => t.Category)
                .Include(t => t.Status)
                .FirstOrDefaultAsync(t => t.TicketID == id.Value);

            if (ticket == null) return NotFound();

            AppUser? assignedUser = null;
            AppUser? createdUser = null;
            AppUser? resolvedUser = null;

            if (!string.IsNullOrWhiteSpace(ticket.AssignedTo))
            {
                assignedUser = await _userManager.FindByNameAsync(ticket.AssignedTo)
                               ?? await _userManager.FindByIdAsync(ticket.AssignedTo);
            }

            if (!string.IsNullOrWhiteSpace(ticket.CreatedBy))
            {
                createdUser = await _userManager.FindByNameAsync(ticket.CreatedBy)
                              ?? await _userManager.FindByIdAsync(ticket.CreatedBy);
            }

            if (!string.IsNullOrWhiteSpace(ticket.ResolvedBy))
            {
                resolvedUser = await _userManager.FindByNameAsync(ticket.ResolvedBy)
                               ?? await _userManager.FindByIdAsync(ticket.ResolvedBy);
            }

            var ticketDetailsVm = new TicketDetailsViewModel
            {
                Ticket = ticket,
                AssignedToUser = assignedUser,
                CreatedByUser = createdUser,
                ResolvedByUser = resolvedUser
            };

            var wrapper = new TicketDetailsSearchViewModel
            {
                TicketDetails = ticketDetailsVm
            };

            // If a query was provided, use it; otherwise default to ticket title (trimmed).
            var searchQuery = !string.IsNullOrWhiteSpace(q) ? q : ticket.Title?.Trim();

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                wrapper.Query = searchQuery;
                try
                {
                    // perform the search (pageSize can be adjusted)
                    var results = await _searchService.SearchAsync(searchQuery, pageSize: 10, page: 1);
                    wrapper.SearchResults = results;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Search service failed for query '{Query}'", searchQuery);
                    // continue to show ticket details even if search fails
                }
            }

            return View(wrapper);
        }

        [HttpGet]
        public IActionResult Create()
        {
            PopulateCategories();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Ticket ticket)
        {
            if (ModelState.IsValid)
            {
                var usernameFromIdentity = User?.Identity?.Name;

                ticket.StatusID = 1; // Set default status to "Open"
                ticket.CreatedDate = DateTime.Now; // Set the created date to now
                ticket.CreatedBy = usernameFromIdentity; // Set the created by to the current user's username
                _ticketContext.Tickets.Add(ticket);
                _ticketContext.SaveChanges();

                return RedirectToAction("Index");
            }

            PopulateCategories();
            return View(ticket);
        }

        private void PopulateCategories()
        {
            var categories = _ticketContext.Categories
                .OrderBy(c => c.CategoryName)
                .ToList();

            ViewBag.Categories = new SelectList(categories, nameof(Category.CategoryID), nameof(Category.CategoryName));
        }

        // GET: Home/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var ticket = await _ticketContext.Tickets
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.TicketID == id.Value);

            if (ticket == null) return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);
            var roles = currentUser != null ? await _userManager.GetRolesAsync(currentUser) : new List<string>();
            var isAgent = roles.Contains("Agent");
            var isClient = roles.Contains("Client");

            if (isAgent)
            {
                // only include users who are in the "Agent" role
                var agentUsers = await _userManager.GetUsersInRoleAsync("Agent");

                ViewBag.Users = agentUsers
                    .OrderBy(u => u.UserName)
                    .Select(u => new SelectListItem
                    {
                        Value = u.UserName,
                        Text = string.IsNullOrWhiteSpace($"{u.FirstName} {u.LastName}".Trim()) ? u.UserName : $"{u.FirstName} {u.LastName} ({u.UserName})",
                        Selected = string.Equals(u.UserName, ticket.AssignedTo, StringComparison.OrdinalIgnoreCase)
                    })
                    .ToList();
            }
            else
            {
                ViewBag.Users = new List<SelectListItem>();
            }

            // filter statuses for clients (only allow StatusID 4 and 6), admins/agents see all
            var statusQuery = _ticketContext.Statuses.AsQueryable();
            if (isClient)
            {
                statusQuery = statusQuery.Where(s => s.StatusID == 4 || s.StatusID == 6);
            }
            var statuses = statusQuery.OrderBy(s => s.StatusName).ToList();
            ViewBag.Statuses = new SelectList(statuses, nameof(Status.StatusID), nameof(Status.StatusName), ticket.StatusID);

            PopulateCategories();

            return View(ticket);
        }

        // POST: Home/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Ticket model)
        {
            if (id != model.TicketID) return BadRequest();

            var currentUser = await _userManager.GetUserAsync(User);
            var roles = currentUser != null ? await _userManager.GetRolesAsync(currentUser) : new List<string>();
            var isAgent = roles.Contains("Agent");
            var isAdmin = roles.Contains("Admin");
            var isClient = roles.Contains("Client");

            // repopulate users list for redisplay only if current user is agent
            if (isAgent)
            {
                var agentUsers = await _userManager.GetUsersInRoleAsync("Agent");

                ViewBag.Users = agentUsers
                    .OrderBy(u => u.UserName)
                    .Select(u => new SelectListItem
                    {
                        Value = u.UserName,
                        Text = string.IsNullOrWhiteSpace($"{u.FirstName} {u.LastName}".Trim()) ? u.UserName : $"{u.FirstName} {u.LastName} ({u.UserName})",
                        Selected = string.Equals(u.UserName, model.AssignedTo, StringComparison.OrdinalIgnoreCase)
                    })
                    .ToList();
            }
            else
            {
                ViewBag.Users = new List<SelectListItem>();
            }

            // repopulate statuses select list for redisplay (clients only see 4 and 6)
            var statusQuery = _ticketContext.Statuses.AsQueryable();
            if (isClient)
            {
                statusQuery = statusQuery.Where(s => s.StatusID == 4 || s.StatusID == 6);
            }
            var statuses = statusQuery.OrderBy(s => s.StatusName).ToList();
            ViewBag.Statuses = new SelectList(statuses, nameof(Status.StatusID), nameof(Status.StatusName), model.StatusID);

            PopulateCategories();

            // enforce client status restriction server-side
            if (isClient && model.StatusID != 4 && model.StatusID != 6)
            {
                ModelState.AddModelError(nameof(model.StatusID), "Clients may only set status to the allowed values.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var ticket = await _ticketContext.Tickets.FirstOrDefaultAsync(t => t.TicketID == id);
            if (ticket == null) return NotFound();

            // Apply updates based on role permissions:
            if (isAdmin)
            {
                ticket.Title = model.Title;
                ticket.Description = model.Description;
                ticket.CategoryID = model.CategoryID;
                ticket.StatusID = model.StatusID;
                ticket.AssignedTo = model.AssignedTo;
            }
            else if (isAgent)
            {
                ticket.StatusID = model.StatusID;
                if (!string.IsNullOrEmpty(model.AssignedTo))
                {
                    var assignedUser = await _userManager.FindByNameAsync(model.AssignedTo);
                    if (assignedUser != null)
                    {
                        ticket.AssignedTo = model.AssignedTo;
                    }
                    else
                    {
                        ModelState.AddModelError(nameof(model.AssignedTo), "Selected user does not exist.");
                        return View(model);
                    }
                }
                else
                {
                    ticket.AssignedTo = null;
                }
            }
            else // client or other roles
            {
                ticket.Title = model.Title;
                ticket.Description = model.Description;
                ticket.CategoryID = model.CategoryID;
                ticket.StatusID = model.StatusID;
                // do NOT change AssignedTo
            }

            await _ticketContext.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            Ticket ticket = _ticketContext.Tickets.Find(id);
            if (ticket == null)
            {
                return NotFound();
            }
            return View(ticket);
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            Ticket ticket = _ticketContext.Tickets.Find(id);
            if (ticket == null)
            {
                return NotFound();
            }
            _ticketContext.Tickets.Remove(ticket);
            _ticketContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
