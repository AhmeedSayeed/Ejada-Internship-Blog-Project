using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.ApiClients;

namespace Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController(IAdminApiClient adminApiClient) : Controller
    {
        // GET: /Admin
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var response = await adminApiClient.GetStatsAsync();
            if (!response.IsSuccess)
            {
                TempData["ErrorMessage"] = response.ErrorMessage;
                return View(null);
            }
            return View(response.Data);
        }

        // GET: /Admin/PendingPosts
        [HttpGet]
        public async Task<IActionResult> PendingPosts(int page = 1)
        {
            var response = await adminApiClient.GetPendingPostsAsync(page);
            if (!response.IsSuccess)
                TempData["ErrorMessage"] = response.ErrorMessage;

            return View(response.Data);
        }

        // GET: /Admin/Users
        [HttpGet]
        public async Task<IActionResult> Users()
        {
            var response = await adminApiClient.GetUsersAsync();
            if (!response.IsSuccess)
                TempData["ErrorMessage"] = response.ErrorMessage;

            return View(response.Data ?? new List<Contract.AdminUserSummaryDto>());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Suspend(int id, bool suspend)
        {
            var response = await adminApiClient.SuspendUserAsync(id, suspend);
            TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
                response.IsSuccess ? (suspend ? "User suspended." : "User unsuspended.") : (response.ErrorMessage ?? "Could not update user.");
            return RedirectToAction("Users");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(int id, string role)
        {
            var response = await adminApiClient.ChangeRoleAsync(id, role);
            TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
                response.IsSuccess ? "Role updated." : (response.ErrorMessage ?? "Could not update role.");
            return RedirectToAction("Users");
        }
    }
}
