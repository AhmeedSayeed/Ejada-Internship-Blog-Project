using AutoMapper;
using Contract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.ApiClients;
using Web.ViewModel;

namespace Web.Controllers
{
    [Authorize]
    public class ProfileController(IUserProfileApiClient userProfileApiClient,
        IMapper mapper) : Controller
    {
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

            ViewBag.CurrentImageUrl = response.Data!.ProfileImageUrl;
            ViewBag.CurrentUserName = response.Data.UserName;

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
                {
                    ModelState.AddModelError(string.Empty, error);
                }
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
    }
}