using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stor.Models;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;
[Authorize]
public class CategoryController : Controller
{
    private readonly AppDbContext _db;
    private readonly IHostingEnvironment _host;
    public CategoryController(AppDbContext db, IHostingEnvironment host)
    {
        _db = db;
        _host = host;
    }
    [AllowAnonymous]
    public IActionResult Index()
    {
        IEnumerable<Category> cats = _db.Categories.ToList();
        return View(cats);
    }
    [Authorize(Roles =  ClsRoles.RoleAdmin)]
    public IActionResult New()
    {
        return View();
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult New(Category category)
    {
        if (ModelState.IsValid)
        {
            string fileName = string.Empty;
            if (category.clientFile != null)
            {
                string myUpload = Path.Combine(_host.WebRootPath, "images");
                fileName = category.clientFile.FileName;
                string fullPath = Path.Combine(myUpload, fileName);
                category.clientFile.CopyTo(new FileStream(fullPath, FileMode.Create));
                category.ImagePath = fileName;
            }
            _db.Categories.Add(category);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        else
        {
            return View(category);
        }
    }

    [HttpPost]
    [Authorize(Roles = ClsRoles.RoleAdmin)]
    public IActionResult EditAjax(int id, string name, string description)
    {
        var category = _db.Categories.FirstOrDefault(c => c.Id == id);
        if (category == null)
            return Json(new { success = false, message = "Category not found." });

        category.Name = name;
        category.Description = description;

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
        var category = _db.Categories.FirstOrDefault(c => c.Id == id);
        if (category == null)
            return Json(new { success = false, message = "Category not found." });

        // تأكد هل فيه منتجات مرتبطة بالكاتيجوري دي؟
        bool hasProducts = _db.Products.Any(p => p.CategoryId == id);
        if (hasProducts)
            return Json(new { success = false, message = "لا يمكن حذف هذا القسم لأنه يحتوي على منتجات مرتبطة." });

        _db.Categories.Remove(category);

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


    // الحل: منع خطأ 404 عند دخول رابط الحذف مباشرة
    [HttpGet]
    public IActionResult Delete(int id)
    {
        // يعيدك لصفحة الأرشيف بدل الخطأ
        return RedirectToAction("Index");
    }
}
