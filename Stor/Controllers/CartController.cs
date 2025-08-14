using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stor.Models;

namespace Stor.Controllers
{
    [Authorize(Roles = ClsRoles.RoleUser + "," + ClsRoles.RoleAdmin)]
    public class CartController : Controller
    {
        private readonly AppDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public CartController(AppDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        private async Task<Cart> GetOrCreateUserCart()
        {
            var userId = _userManager.GetUserId(User);

            var cart = await _db.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    Items = new List<CartItem>()
                };

                _db.Carts.Add(cart);
                await _db.SaveChangesAsync();
            }

            return cart;
        }

        // صفحة عرض محتويات الكارت
        public async Task<IActionResult> Index()
        {
            var cart = await GetOrCreateUserCart();
            return View(cart);
        }

        // إضافة منتج للكارت
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId)
        {
            var cart = await GetOrCreateUserCart();

            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    ProductId = productId,
                    Quantity = 1
                });
            }

            await _db.SaveChangesAsync();

            return Ok();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
       
        public async Task<IActionResult> RemoveFromCart(int productId)
        {
            var userId = _userManager.GetUserId(User);
            var cart = await _db.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart != null)
            {
                var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
                if (item != null)
                {
                    cart.Items.Remove(item);
                    await _db.SaveChangesAsync();
                }
            }

            return RedirectToAction("Index");
        }
        [HttpPost]
        
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckoutAjax()
        {
            var userId = _userManager.GetUserId(User);
            var cart = await _db.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.Items.Any())
                return Json(new { success = false, message = "السلة فارغة." });

            // هنا ممكن تحفظ طلب في جدول Orders مثلاً أو أي حاجة تحبها
            // حالياً هنكتفي بمسح السلة:

            cart.Items.Clear();
            await _db.SaveChangesAsync();

            return Json(new { success = true, message = "✅ تم إتمام الطلب بنجاح!" });
        }

    }
}
