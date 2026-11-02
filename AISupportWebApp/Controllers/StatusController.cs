using AISupportWebApp.Data;
using AISupportWebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AISupportWebApp.Controllers
{
    [Authorize]
    public class StatusController : Controller
    {
        private readonly ApplicationDbContext _statusContext;

        public StatusController(ApplicationDbContext db)
        {
            _statusContext = db;
        }
        // GET: StatusController
        public IActionResult Index()
        {
            List<Status> statuses = _statusContext.Statuses.ToList();
            return View(statuses);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Status status)
        {
            if (ModelState.IsValid)
            {
                _statusContext.Statuses.Add(status);
                _statusContext.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(status);

        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Status status = _statusContext.Statuses.Find(id);
            if (status == null)
            {
                return NotFound();
            }
            return View(status);
        }
        [HttpPost]
        public IActionResult Edit(Status status)
        {
            if (ModelState.IsValid)
            {
                _statusContext.Statuses.Update(status);
                _statusContext.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(status);
        }
        [HttpGet]
        public IActionResult Delete(int? id)
        {
            Status status = _statusContext.Statuses.Find(id);
            if (status == null)
            {
                return NotFound();
            }
            return View(status);
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            Status status = _statusContext.Statuses.Find(id);
            if (status == null)
            {
                return NotFound();
            }
            _statusContext.Statuses.Remove(status);
            _statusContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
