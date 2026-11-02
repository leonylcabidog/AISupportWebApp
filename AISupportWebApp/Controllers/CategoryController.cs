using AISupportWebApp.Data;
using AISupportWebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AISupportWebApp.Controllers
{
    [Authorize]
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _categoryContext;

        public CategoryController(ApplicationDbContext db)
        {
            _categoryContext = db;
        }
        public IActionResult Index()
        {
            //List<Category> categories = _cat.tblcategories.ToList();
            List<Category> categories = _categoryContext.Categories.ToList();
            return View(categories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                _categoryContext.Categories.Add(category);
                _categoryContext.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(category);
        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            Category category = _categoryContext.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost]
        public IActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                _categoryContext.Update(category);
                _categoryContext.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(category);
        }
        [HttpGet]
        public IActionResult Delete(int? id)
        {
            Category category = _categoryContext.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            Category category = _categoryContext.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            _categoryContext.Categories.Remove(category);
            _categoryContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
