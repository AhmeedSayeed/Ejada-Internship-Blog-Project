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
    public class RatingController : ControllerBase
    {
        private readonly IRatingService _ratingService;

        public RatingController(IRatingService ratingService)
        {
            _ratingService = ratingService;
        }

        [HttpPost]
        [Route("{postId}/Rating")]
        [Authorize(Roles = "Reader")]
        public async Task<ActionResult<RatingDetailsDto>> CreateRating(int postId, CreateRatingDto ratingDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var createdRating = await _ratingService.CreateRatingAsync(postId, ratingDto, userId);
                return Ok(createdRating);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }

        [HttpPut]
        [Route("{postId}/Rating")]
        [Authorize(Roles = "Reader")]
        public async Task<ActionResult<RatingDetailsDto>> UpdateRating(int postId, UpdateRatingDto ratingDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var rating = await _ratingService.UpdateRatingAsync(postId, ratingDto, userId);
                return Ok(rating);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }
        [HttpDelete]
        [Route("{postId}/Rating")]
        [Authorize(Roles = "Reader")]
        public async Task<ActionResult<RatingDetailsDto>> DeleteRating(int postId)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var rating = await _ratingService.DeleteRatingAsync(postId, userId);
                return Ok(rating);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }
        [HttpGet]
        [Route("{postId}/Rating")]
        [Authorize(Roles = "Reader,Admin")]
        public async Task<ActionResult<RatingDetailsDto>> IsRated(int postId)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var rating = await _ratingService.IsRatedAsync(postId,userId);
                return Ok(rating);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiErrors.From(new[] { ex.Message }));
            }
        }
    }
}