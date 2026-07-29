using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.ApiClients;

namespace Web.Controllers
{
    [Authorize(Roles = "Reader")]
    public class RatesController(IRateApiClient rateApiClient) : Controller
    {
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int postId, int value)
        {
            var response = await rateApiClient.RateAsync(postId, value);

            if (!response.IsSuccess)
            {
                TempData["ErrorMessage"] = response.ErrorMessage;
            }

            return RedirectToAction("Details", "Posts", new { id = postId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int postId, int value)
        {
            var response = await rateApiClient.UpdateRatingAsync(postId, value);

            if (!response.IsSuccess)
            {
                TempData["ErrorMessage"] = response.ErrorMessage;
            }

            return RedirectToAction("Details", "Posts", new { id = postId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int postId)
        {
            var response = await rateApiClient.DeleteRatingAsync(postId);

            if (!response.IsSuccess)
            {
                TempData["ErrorMessage"] = response.ErrorMessage;
            }

            return RedirectToAction("Details", "Posts", new { id = postId });
        }
        [HttpGet]
        public async Task<IActionResult> GetMyRating(int postId)
        {
            var response = await rateApiClient.GetMyRatingAsync(postId);

            if (!response.IsSuccess)
            {
                return BadRequest(response.ErrorMessage);
            }

            return Ok(response.Data);
        }
    }
}