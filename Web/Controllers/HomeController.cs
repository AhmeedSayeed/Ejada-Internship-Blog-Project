using System.Diagnostics;
using Contract;
using Microsoft.AspNetCore.Mvc;
using Web.ApiClients;
using Web.Models;

namespace Web.Controllers
{
    public class HomeController(IPostsApiClient postsApiClient) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var response = await postsApiClient.GetPostsAsync(new PostQueryDto(Page: 1, PageSize: 3, SortBy: "recent", PostStatus: "Approved"));
            var featured = response.IsSuccess ? response.Data?.Items : null;
            return View(featured ?? new List<PostDto>());
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
