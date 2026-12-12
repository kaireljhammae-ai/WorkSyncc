
using Microsoft.AspNetCore.Mvc;
using WorkSync.Models;
using WorkSync.Services;
using System;
using System.Linq;

namespace WorkSync.Controllers
{
    public class ManagerController : Controller
    {
        public IActionResult Index()
        {
            var requests = ManagerSampleData.Requests;

            var managerName = User.Identity?.Name ?? "Manager";

            var firstName = managerName.Split(
                new[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries
            ).FirstOrDefault() ?? "Manager";

            if (firstName.Contains("@"))
            {
                firstName = firstName.Split('@')[0];
            }

            var model = new ManagerDashboardViewModel
            {
                FirstName = firstName,
                TotalEmployees = ManagerSampleData.Employees.Count,
                PendingRequests = requests.Count(r => r.Status == "Pending"),
                ApprovedLeaves = requests.Count(r =>
                    r.RequestType == "Leave" && r.Status == "Approved"),
                OvertimeRequests = requests.Count(r =>
                    r.RequestType == "Overtime"),
                RecentRequests = requests
                    .OrderByDescending(r => r.DateSubmitted)
                    .Take(5)
                    .ToList()
            };

            return View("Index", model);
        }

        public IActionResult PendingRequests()
        {
            return ShowRequests("All", "Pending Requests");
        }

        public IActionResult LeaveRequests()
        {
            return ShowRequests("Leave", "Leave Requests");
        }

        public IActionResult OvertimeRequests()
        {
            return ShowRequests("Overtime", "Overtime Requests");
        }

        public IActionResult UndertimeRequests()
        {
            return ShowRequests("Undertime", "Undertime Requests");
        }

        public IActionResult RequestHistory()
        {
            var model = new RequestsPageViewModel
            {
                PageTitle = "Request History",
                FilterType = "All",
                Requests = ManagerSampleData.Requests
                    .Where(r => r.Status != "Pending")
                    .OrderByDescending(r => r.DateSubmitted)
                    .ToList()
            };

            return View(model);
        }

        public IActionResult EmployeeManagement()
        {
            return View(ManagerSampleData.Employees);
        }

        private ViewResult ShowRequests(string type, string title)
        {
            var model = new RequestsPageViewModel
            {
                PageTitle = title,
                FilterType = type,
                Requests = ManagerSampleData.Requests
                    .Where(r => r.Status == "Pending")
                    .Where(r => type == "All" || r.RequestType == type)
                    .OrderByDescending(r => r.DateSubmitted)
                    .ToList()
            };

            return View("PendingRequests", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Approve(int id)
        {
            var request = ManagerSampleData.Requests
                .FirstOrDefault(r => r.Id == id);

            if (request != null && request.Status == "Pending")
            {
                request.Status = "Approved";
                TempData["SuccessMessage"] = "Request approved successfully.";
            }

            return RedirectToAction(nameof(PendingRequests));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reject(int id)
        {
            var request = ManagerSampleData.Requests
                .FirstOrDefault(r => r.Id == id);

            if (request != null && request.Status == "Pending")
            {
                request.Status = "Rejected";
                TempData["SuccessMessage"] = "Request rejected successfully.";
            }

            return RedirectToAction(nameof(PendingRequests));
        }
    }
}
