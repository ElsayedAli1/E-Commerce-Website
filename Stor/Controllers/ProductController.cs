using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stor.Migrations;
using Stor.Models;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace Stor.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IHostingEnvironment _host;
        public ProductController(AppDbContext db, IHostingEnvironment host)
        {
            _db = db;
            _host = host;
        }
        [AllowAnonymous]
        public IActionResult Index()
        {
            
            return View();
        }
        [AllowAnonymous]
        public IActionResult ListByCategory(int id)
        {
            var products = _db.Products
                .Where(p => p.CategoryId == id)
                .ToList();

            var category = _db.Categories.FirstOrDefault(c => c.Id == id);
            ViewBag.CategoryName = category?.Name ?? "Unknown";
            ViewBag.CategoryId = category.Id;
            return View(products);
        }
        [Authorize(Roles = ClsRoles.RoleAdmin)]
        public IActionResult New(int categoryId)
        {
            var product = new Product
            {
                CategoryId = categoryId
            };

            return View(product);
        }
        //POST
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = ClsRoles.RoleAdmin)]
        public IActionResult New(Product product)
        {
            if (ModelState.IsValid)
            {
                string fileName = string.Empty;
                if (product.clientFileprod != null)
                {
                    string myUpload = Path.Combine(_host.WebRootPath, "images");
                    fileName = product.clientFileprod.FileName;
                    string fullPath = Path.Combine(myUpload, fileName);
                    product.clientFileprod.CopyTo(new FileStream(fullPath, FileMode.Create));
                    product.ImagePath = fileName;
                }
                _db.Products.Add(product);
                _db.SaveChanges();

                return RedirectToAction("ListByCategory", "Product", new { id = product.CategoryId });
            }

            return View(product); 
        }
        [HttpPost]
        [Authorize(Roles = ClsRoles.RoleAdmin)]
        public IActionResult UpdateAjax(int id, string name, decimal price, string description)
        {
            var product = _db.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return Json(new { success = false, message = "Product not found." });

            product.Name = name;
            product.Price = price;
            product.Description = description;

            try
            {
                _db.SaveChanges();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpPost]
        [Authorize(Roles = ClsRoles.RoleAdmin)]
        public IActionResult DeleteAjax(int id)
        {
            var product = _db.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return Json(new { success = false, message = "Product not found." });

            _db.Products.Remove(product);

            try
            {
                _db.SaveChanges();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        [HttpGet]
        [Authorize(Roles = ClsRoles.RoleUser + "," + ClsRoles.RoleAdmin)]
        public IActionResult GetDetailsAjax(int id)
        {
            var product = _db.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return Json(new { success = false, message = "Product not found." });

            return Json(new
            {
                success = true,
                data = new
                {
                    name = product.Name,
                    price = product.Price,
                    description = product.Description,
                    imagePath = product.ImagePath
                }
            });
        }

    }
}
