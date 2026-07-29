using API;
using Blog_Project.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Blog_Project.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LikesController : ControllerBase
    {
        private readonly ILikeService _likeService;

        public LikesController(ILikeService likeService)
        {
            _likeService = likeService;
        }

        [HttpPost]
        [Route("{postId}/Like")]
        [Authorize(Roles = "Reader")]
        public async Task<ActionResult<CommentDetailsDto>> CreateLike(int postId)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var createdLike = await _likeService.CreateLikeAsync(postId, userId);
                return Ok(createdLike);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }

        [HttpDelete]
        [Route("{postId}/Like")]
        [Authorize(Roles = "Reader,Admin")]
        public async Task<ActionResult> DeleteLike(int postId)
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var like = await _likeService.DeleteLikeAsync(postId, userId);
                return Ok(like);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }

        [HttpGet]
        [Route("{postId}/Likes")]
        public async Task<ActionResult<int>> GetLikes(int postId)
        {
            try
            {
                var likesCount = await _likeService.GetLikesAsync(postId);
                return Ok(likesCount);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }
        [HttpGet]
        [Route("{postId}/is-liked")]
        public async Task<ActionResult<bool>> IsLiked(int postId)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var like = await _likeService.IsLike(postId,userId);
                return Ok(like);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }

    }
}