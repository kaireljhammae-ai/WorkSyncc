
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WorkSync.Controllers
{
    [Authorize(Roles = "Manager")]
    public class ManagerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult EmployeeManagement()
        {
            return View();
        }

        public IActionResult PendingRequests()
        {
            return View();
        }
    }
}
