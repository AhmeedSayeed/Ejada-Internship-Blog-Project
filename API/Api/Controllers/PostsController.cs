using API.Application.DTOs;
using API.Application.Interfaces;
using API.Application.Services;
using API.Data;
using API.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        private readonly IPostService _postService;
        private readonly IPostImgService _postImgService;
        private readonly IRatingService _ratingService;
        public PostsController(IPostService postService, IPostImgService postImgService, IRatingService ratingService)
        {
            _postService = postService;
            _postImgService = postImgService;
            _ratingService = ratingService;
        }

        [HttpPost]
        [Authorize(Roles = "Author")]
        public async Task<ActionResult<PostDto>> CreatePost(CreatePostDto postDto)
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var post = await _postService.CreatePostAsync(postDto, userId);
                return Ok(post);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetPostsWithFilter([FromQuery] PostQueryDto query)
        {
            try
            {
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int? currentUserId = userIdClaim != null ? int.Parse(userIdClaim) : null;

                bool isAdmin = User.IsInRole("Admin");

                if (!isAdmin && query.AuthorId != currentUserId)
                {
                    query = query with { PostStatus = PostStatus.Approved };
                }
                var posts = await _postService.GetPostsWithFilterAsync(query);
                return Ok(posts);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }

        [HttpGet]
        [Route("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<PostDto>> GetPostById(int id)
        {
            try
            {
                int? userId = User.Identity?.IsAuthenticated == true
                    ? int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)
                    : null;
                bool isAdmin = User.IsInRole("Admin");

                var post = await _postService.GetPostByIdAsync(id, isAdmin, userId);
                return Ok(post);
            }
            catch (Exception ex)
            {
                return NotFound(ApiErrors.From(new[] { ex.Message }));
            }
        }

        [HttpPut]
        [Route("{id}/Submit")]
        [Authorize(Roles = "Author")]
        public async Task<ActionResult<PostDto>> SubmitPostById(int id)
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var post = await _postService.SubmitPostAsync(id, userId);
                return Ok(post);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }

        [HttpPut]
        [Route("{id}/Approve")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PostDto>> ApprovePostById(int id)
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var post = await _postService.ApprovePostAsync(id, userId);
                return Ok(post);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }

        [HttpPut]
        [Route("{id}")]
        [Authorize(Roles = "Author")]
        public async Task<ActionResult<PostDto>> UpdatePost(int id, UpdatePostDto postDto)
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var post = await _postService.UpdatePostAsync(id, postDto, userId);
                return Ok(post);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }

        [HttpDelete]
        [Route("{id}")]
        [Authorize(Roles = "Author")]
        public async Task<ActionResult> DeletePost(int id)
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var post = await _postService.DeletePostAsync(id, userId);
                return Ok(post);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }

        [HttpPut]
        [Route("{id}/Reject")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PostDto>> RejectPostById(int id)
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var post = await _postService.RejectPostAsync(id, userId);
                return Ok(post);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }

        [HttpPost("images")]
        [Authorize(Roles = "Author")]
        public async Task<IActionResult> UploadImage([FromForm] PostImageDto postimg)
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var imageUrl = await _postImgService.UploadPostImageAsync(userId, postimg);
                return Ok(new { ImageUrl = imageUrl });
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }

        [HttpGet]
        [Route("{PostId}/Images")]
        public async Task<IActionResult> GetImages(int PostId)
        {
            try
            {
                var images = await _postImgService.GetPostImagesAsync(PostId);
                return Ok(images);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }

        [HttpDelete]
        [Route("{imageId}/Images")]
        [Authorize(Roles = "Author")]
        public async Task<IActionResult> DeleteImage(int imageId)
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                await _postImgService.DeletePostImageAsync(imageId, userId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }

        [HttpGet]
        [Route("{postId}/Rating")]
        public async Task<ActionResult<double>> AvgRating(int postId)
        {
            try
            {
                var rating = await _ratingService.AvgRatingAsync(postId);
                return Ok(rating);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }
    }
}