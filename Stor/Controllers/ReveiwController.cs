using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stor.Models;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace Stor.Controllers
{
    [Authorize]
    public class ReveiwController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IHostingEnvironment _host;
        public ReveiwController(AppDbContext db, IHostingEnvironment host)
        {
            _db = db;
            _host = host;
        }
        [AllowAnonymous]
        public IActionResult Index()
        {
            IEnumerable<Review> reviewslist=_db.reviews.ToList();
            return View(reviewslist);
        }
        [Authorize(Roles = ClsRoles.RoleUser + "," + ClsRoles.RoleAdmin)]
        public IActionResult New()
        {

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult New(Review review)
        {
            _db.reviews.Add(review);
            _db.SaveChanges();
            return RedirectToAction("Index","Category");
            return Ok();
        }
    }
}
