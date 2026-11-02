using AISupportWebApp.Data;
using AISupportWebApp.Models;
using AISupportWebApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AISupportWebApp.Controllers
{
    [Authorize]
    public class TicketController : Controller
    {
        private readonly ApplicationDbContext _ticketContext;
        private readonly UserManager<AppUser> _userManager;


        public TicketController(ApplicationDbContext db, UserManager<AppUser> userManager)
        {
            _ticketContext = db;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            List<Ticket> tickets = _ticketContext.Tickets
                .Include(t => t.Category)
                .Include(t => t.Status)
                .ToList();

            return View(tickets);

        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var ticket = await _ticketContext.Tickets
                .Include(t => t.Category)
                .Include(t => t.Status)
                .FirstOrDefaultAsync(t => t.TicketID == id.Value);

            if (ticket == null) return NotFound();

            AppUser? createdUser = null;
            AppUser? resolvedUser = null;

            if (!string.IsNullOrWhiteSpace(ticket.CreatedBy))
            {
                // try username first, then id
                createdUser = await _userManager.FindByNameAsync(ticket.CreatedBy)
                              ?? await _userManager.FindByIdAsync(ticket.CreatedBy);
            }

            if (!string.IsNullOrWhiteSpace(ticket.ResolvedBy))
            {
                resolvedUser = await _userManager.FindByNameAsync(ticket.ResolvedBy)
                               ?? await _userManager.FindByIdAsync(ticket.ResolvedBy);
            }

            var vm = new TicketDetailsViewModel
            {
                Ticket = ticket,
                CreatedByUser = createdUser,
                ResolvedByUser = resolvedUser
            };

            return View(vm);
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

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Ticket ticket = _ticketContext.Tickets.Find(id);
            if (ticket == null)
            {
                return NotFound();
            }
            PopulateCategories();
            return View(ticket);
        }
        [HttpPost]
        public IActionResult Edit(Ticket ticket)
        {
            if (ModelState.IsValid)
            {
                var existing = _ticketContext.Tickets.Find(ticket.TicketID);
                if (existing == null) return NotFound();

                // Update only the editable fields; preserve StatusID, CreatedDate, etc.
                existing.Title = ticket.Title;
                existing.Description = ticket.Description;
                existing.CategoryID = ticket.CategoryID;
                // if you want to allow status changes, validate and set it explicitly here:
                // existing.StatusID = ticket.StatusID;

                _ticketContext.SaveChanges();
                return RedirectToAction("Index");


                //_ticketContext.Tickets.Update(ticket);
                //_ticketContext.SaveChanges();
                //return RedirectToAction("Index");
            }
            PopulateCategories();
            return View(ticket);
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
