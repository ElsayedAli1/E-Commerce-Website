using Microsoft.AspNetCore.Mvc;

namespace Stor.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
            
        }
    }
}
