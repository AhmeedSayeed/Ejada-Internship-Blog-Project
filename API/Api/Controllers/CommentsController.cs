using API;
using API.Application.Services;
using Blog_Project.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Blog_Project.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpGet]
        [Route("{postId}/comments")]
        public async Task<ActionResult> GetCommentsAsync(int postId)
        {
            try
            {
                var comments = await _commentService.GetCommentsAsync(postId);
                return Ok(comments);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }

        [HttpPost]
        [Route("{postId}/comments")]
        [Authorize(Roles = "Reader")]
        public async Task<ActionResult<CommentDetailsDto>> CreateComment(int postId, CreateCommentDto commentDetailsDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var createdComment = await _commentService.CreateCommentAsync(postId, commentDetailsDto, userId);
                return Ok(createdComment);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }

        [HttpDelete]
        [Route("{id}")]
        [Authorize(Roles = "Reader,Admin")]
        public async Task<ActionResult> DeleteComment(int id)
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var comment = await _commentService.DeleteCommentAsync(id, userId);
                return Ok(comment);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }

        [HttpPut]
        [Route("{id}/Reject")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CommentDetailsDto>> RejectCommentById(int id)
        {
            try
            {
                var comment = await _commentService.RejectCommentAsync(id);
                return Ok(comment);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }

        [HttpPut]
        [Route("{id}/Approve")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CommentDetailsDto>> ApproveCommentById(int id)
        {
            try
            {
                var comment = await _commentService.ApproveCommentAsync(id);
                return Ok(comment);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }

        [HttpPut]
        [Route("{id}/Flag")]
        [Authorize(Roles = "Reader")]
        public async Task<ActionResult<CommentDetailsDto>> FlagCommentById(int id)
        {
            try
            {
                var comment = await _commentService.FlagCommentAsync(id);
                return Ok(comment);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }
    }
}