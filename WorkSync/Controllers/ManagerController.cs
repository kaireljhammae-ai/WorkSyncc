using Microsoft.AspNetCore.Mvc;

namespace WorkSync.Controllers
{
    public class ManagerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
