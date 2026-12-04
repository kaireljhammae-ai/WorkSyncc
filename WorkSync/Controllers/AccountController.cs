using Microsoft.AspNetCore.Mvc;

namespace WorkSync.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Role()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login(string role = "Employee")
        {
            ViewBag.Role = role;
            return View();
        }
    }
}