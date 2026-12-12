
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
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
        public IActionResult Role()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login(string role = "Employee")
        {
            if (role != "Employee" && role != "Manager")
                role = "Employee";

            ViewBag.Role = role;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            string email,
            string password,
            string role)
        {
            if (role != "Employee" && role != "Manager")
            {
                ViewBag.Role = "Employee";
                ViewBag.Error = "Invalid account type.";
                return View();
            }

            var user = _userStore.Login(email, password, role);

            if (user == null)
            {
                ViewBag.Role = role;
                ViewBag.Error =
                    "Incorrect email, password, or account type.";

                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            if (user.Role == "Manager")
                return RedirectToAction("Index", "Manager");

            return RedirectToAction("Index", "Employee");
        }

        [HttpGet]
        public IActionResult Signup(string role = "Employee")
        {
            if (role != "Employee" && role != "Manager")
                role = "Employee";

            ViewBag.Role = role;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Signup(
            string fullName,
            string email,
            string password,
            string confirmPassword,
            string role)
        {
            if (role != "Employee" && role != "Manager")
                role = "Employee";

            ViewBag.Role = role;

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                ViewBag.Error = "Please complete all fields.";
                return View();
            }

            if (password.Length < 8)
            {
                ViewBag.Error =
                    "Password must contain at least 8 characters.";

                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.Error = "Passwords do not match.";
                return View();
            }

            bool registered = _userStore.Register(
                fullName,
                email,
                password,
                role
            );

            if (!registered)
            {
                ViewBag.Error =
                    "This email is already registered.";

                return View();
            }

            TempData["Success"] =
                "Account created successfully. You can now sign in.";

            return RedirectToAction("Login", new { role = role });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction("Index", "Home");
        }
    }
}
