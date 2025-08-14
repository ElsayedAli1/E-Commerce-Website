using Microsoft.AspNetCore.Mvc;
using Stor.Models;

namespace Stor.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var categories = _db.Categories.ToList();
            var reviews = _db.reviews.ToList();

            ViewBag.Categories = categories;
            ViewBag.Reviews = reviews;

            return View();
        }
    }
}
