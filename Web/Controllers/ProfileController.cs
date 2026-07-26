using AutoMapper;
using Contract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Web.ApiClients;
using Web.ViewModel;

namespace Web.Controllers
{
    [Authorize]
    public class ProfileController(IUserProfileApiClient userProfileApiClient,
        IMapper mapper) : Controller
    {
        private int? GetCurrentUserId()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return idClaim is null ? null : int.Parse(idClaim);
        }

        // GET: /Profile
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var response = await userProfileApiClient.GetMyProfileAsync();

            if (!response.IsSuccess)
            {
                TempData["ErrorMessage"] = response.ErrorMessage;
                return RedirectToAction("Index", "Home");
            }

            var viewModel = mapper.Map<MyProfileViewModel>(response.Data);
            return View(viewModel);
        }

        // GET: /Profile/Edit
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var response = await userProfileApiClient.GetMyProfileAsync();
            if (!response.IsSuccess)
            {
                TempData["ErrorMessage"] = response.ErrorMessage;
                return RedirectToAction("Index");
            }

            var viewModel = mapper.Map<UpdateProfileViewModel>(response.Data);
            return View(viewModel);
        }

        // POST: /Profile/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateProfileViewModel viewModel)
        {
            var dto = mapper.Map<UpdateProfileDto>(viewModel);
            var response = await userProfileApiClient.UpdateMyProfileAsync(dto);

            if (!response.IsSuccess)
            {
                foreach (var error in response.Errors ?? new List<string>())
                    ModelState.AddModelError(string.Empty, error);

                return View(viewModel);
            }

            TempData["SuccessMessage"] = "Profile updated successfully.";
            return RedirectToAction("Index");
        }

        // POST: /Profile/UpdateImage
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateImage(IFormFile? profileImage)
        {
            if (profileImage is null || profileImage.Length == 0)
            {
                TempData["ErrorMessage"] = "Please choose an image to upload.";
                return RedirectToAction("Edit");
            }

            var response = await userProfileApiClient.UpdateProfileImageAsync(profileImage);

            if (!response.IsSuccess)
            {
                TempData["ErrorMessage"] = response.ErrorMessage ?? "Failed to update profile image.";
                return RedirectToAction("Edit");
            }

            TempData["SuccessMessage"] = "Profile image updated successfully.";
            return RedirectToAction("Edit");
        }

        // GET: /Profile/Details/5
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            if (GetCurrentUserId() == id)
                return RedirectToAction("Index");

            var response = await userProfileApiClient.GetPublicProfileAsync(id);
            if (!response.IsSuccess)
            {
                TempData["ErrorMessage"] = response.ErrorMessage;
                return RedirectToAction("Index", "Home");
            }

            var viewModel = mapper.Map<PublicProfileViewModel>(response.Data);
            viewModel.UserId = id;

            var currentUserId = GetCurrentUserId();
            if (currentUserId.HasValue)
            {
                var followingResponse = await userProfileApiClient.GetFollowingAsync();
                if (followingResponse.IsSuccess)
                    viewModel.IsFollowing = followingResponse.Data?.Any(u => u.UserId == id) ?? false;
            }

            return View(viewModel);
        }

        // POST: /Profile/Follow/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Follow(int id)
        {
            var response = await userProfileApiClient.FollowUserAsync(id);
            if (!response.IsSuccess)
                TempData["ErrorMessage"] = response.ErrorMessage ?? "Could not follow this user.";

            return RedirectToAction("Details", new { id });
        }

        // POST: /Profile/Unfollow/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unfollow(int id)
        {
            var response = await userProfileApiClient.UnfollowUserAsync(id);
            if (!response.IsSuccess)
                TempData["ErrorMessage"] = response.ErrorMessage ?? "Could not unfollow this user.";

            return RedirectToAction("Details", new { id });
        }

        // GET: /Profile/Following
        [HttpGet]
        public async Task<IActionResult> Following()
        {
            var response = await userProfileApiClient.GetFollowingAsync();
            if (!response.IsSuccess)
                TempData["ErrorMessage"] = response.ErrorMessage;

            return View("UserList", new UserListViewModel
            {
                PageTitle = "Following",
                Users = response.Data ?? Enumerable.Empty<UserSummaryDto>()
            });
        }

        // GET: /Profile/Followers
        [HttpGet]
        public async Task<IActionResult> Followers()
        {
            var currentUserId = GetCurrentUserId()!.Value;
            var response = await userProfileApiClient.GetFollowersAsync(currentUserId);
            if (!response.IsSuccess)
                TempData["ErrorMessage"] = response.ErrorMessage;

            return View("UserList", new UserListViewModel
            {
                PageTitle = "Followers",
                Users = response.Data ?? Enumerable.Empty<UserSummaryDto>()
            });
        }

        // GET: /Profile/FollowingOf/5
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> FollowingOf(int id)
        {
            var response = await userProfileApiClient.GetFollowingForUserAsync(id);
            if (!response.IsSuccess)
                TempData["ErrorMessage"] = response.ErrorMessage;

            return View("UserList", new UserListViewModel
            {
                PageTitle = "Following",
                Users = response.Data ?? Enumerable.Empty<UserSummaryDto>()
            });
        }

        // GET: /Profile/FollowersOf/5
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> FollowersOf(int id)
        {
            var response = await userProfileApiClient.GetFollowersAsync(id);
            if (!response.IsSuccess)
                TempData["ErrorMessage"] = response.ErrorMessage;

            return View("UserList", new UserListViewModel
            {
                PageTitle = "Followers",
                Users = response.Data ?? Enumerable.Empty<UserSummaryDto>()
            });
        }
    }
}