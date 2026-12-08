
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WorkSync.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult MyRequests()
        {
            return View();
        }

        public IActionResult ApplyLeave()
        {
            return View();
        }
    }
}
