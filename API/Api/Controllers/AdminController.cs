using API.Application.Interfaces;
using API.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Api.Controllers
{
    [Route("api/admin")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IPostService _postService;
        private readonly IAdminUserService _adminUserService;

        public AdminController(IPostService postService, IAdminUserService adminUserService)
        {
            _postService = postService;
            _adminUserService = adminUserService;
        }

        [HttpGet("dashboard/stats")]
        public async Task<IActionResult> GetStats()
        {
            try { return Ok(await _postService.GetDashboardStatsAsync()); }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpGet("posts/pending")]
        public async Task<IActionResult> GetPending([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try { return Ok(await _postService.GetPendingPostsAsync(page, pageSize)); }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            try { return Ok(await _adminUserService.GetUsersAsync()); }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpPut("users/{id}/suspend")]
        public async Task<IActionResult> Suspend(int id, [FromQuery] bool suspend = true)
        {
            try { await _adminUserService.SuspendUserAsync(id, suspend); return Ok(); }
            catch (Exception ex) { return NotFound(ex.Message); }
        }

        [HttpPut("users/{id}/role")]
        public async Task<IActionResult> ChangeRole(int id, ChangeUserRoleDto dto)
        {
            try { await _adminUserService.ChangeUserRoleAsync(id, dto.Role); return Ok(); }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
    }
}