using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.ApiClients;

namespace Web.Controllers
{
    [Authorize(Roles = "Reader")]
    public class CommentsController(ICommentApiClient commentApiClient) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> GetComments(int postId)
        {
            var response = await commentApiClient.GetCommentsAsync(postId);

            if (!response.IsSuccess)
                return BadRequest(response.ErrorMessage);

            return Ok(response.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int postId, string content)
        {
            var response = await commentApiClient.CreateCommentAsync(postId, content);

            if (!response.IsSuccess)
            {
                TempData["ErrorMessage"] = response.ErrorMessage;
            }

            return RedirectToAction("Details", "Posts", new { id = postId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int commentId, int postId)
        {
            var response = await commentApiClient.DeleteCommentAsync(commentId);

            if (!response.IsSuccess)
            {
                TempData["ErrorMessage"] = response.ErrorMessage;
            }

            return RedirectToAction("Details", "Posts", new { id = postId });
        }
    }
}
