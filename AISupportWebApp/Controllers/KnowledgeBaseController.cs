using System.Threading.Tasks;
using AISupportWebApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace AISupportWebApp.Controllers
{
    public class KnowledgeBaseController : Controller
    {
        private readonly SearchService _search;

        public KnowledgeBaseController(SearchService search)
        {
            _search = search;
        }

        // GET: /KnowledgeBase/Search?q=...
        public async Task<IActionResult> Search(string q, int page = 1)
        {
            var results = await _search.SearchAsync(q ?? string.Empty, pageSize: 10, page: page);
            return View(results);
        }

        public async Task<IActionResult> Details(string id)
        {
            var doc = await _search.GetByIdAsync(id);
            if (doc == null) return NotFound();
            return View(doc);
        }
    }
}
