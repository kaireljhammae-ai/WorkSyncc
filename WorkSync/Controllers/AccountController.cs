using Microsoft.AspNetCore.Mvc;
using WorkSync.Services;

namespace WorkSync.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserStore _userStore;

        public AccountController(UserStore userStore)
        {
            _userStore = userStore;
        }

        [HttpGet]
        public IActionResult Login(string role = "Employee")
        {
            ViewBag.Role = role;
            return View();
        }


    }
}