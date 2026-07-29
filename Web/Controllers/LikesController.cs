using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.ApiClients;

[Authorize(Roles = "Reader")]
public class LikesController : Controller
{
    private readonly ILikeApiClient _likeApiClient;

    public LikesController(ILikeApiClient likeApiClient)
    {
        _likeApiClient = likeApiClient;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Like(int postId)
    {
        var response = await _likeApiClient.CreateLikeAsync(postId);

        if (!response.IsSuccess)
        {
            TempData["ErrorMessage"] = response.ErrorMessage;
        }

        return RedirectToAction("Details", "Posts", new { id = postId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unlike(int postId)
    {
        var response = await _likeApiClient.DeleteLikeAsync(postId);

        if (!response.IsSuccess)
        {
            TempData["ErrorMessage"] = response.ErrorMessage;
        }

        return RedirectToAction("Details", "Posts", new { id = postId });
    }
}