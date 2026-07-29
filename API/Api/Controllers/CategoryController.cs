using API;
using Blog_Project.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController(ICategoryService categoryService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var result = await categoryService.GetCategoriesAsync();
            if (!result.IsSuccess)
                return BadRequest(ApiErrors.From(result.Error));
            return Ok(result.Value);
        }
    }
}
