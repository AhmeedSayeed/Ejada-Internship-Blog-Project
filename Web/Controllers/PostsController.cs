using AutoMapper;
using Contract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using Web.ApiClients;
using Web.ViewModel;

namespace Web.Controllers
{
    public class PostsController(IPostsApiClient postsApiClient,
        IUserProfileApiClient userProfileApiClient, ILikeApiClient likeApiClient,
        ICategoryApiClient categoryApiClient,
        IRateApiClient rateApiClient,
        ICategoryApiClient categoryApiClient,
        ICommentApiClient commentApiClient,
        IMapper mapper) : Controller
    {
        private int? GetCurrentUserId()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return idClaim is null ? null : int.Parse(idClaim);
        }

        // GET: /Posts
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Index([FromQuery] PostQueryDto query)
        {
            var currentUserId = GetCurrentUserId();
            var isAdmin = User.IsInRole("Admin");

            if (!isAdmin && query.AuthorId != currentUserId)
            {
                query = query with { PostStatus = "Approved" };
            }

            var response = await postsApiClient.GetPostsAsync(query);
            if (!response.IsSuccess)
            {
                TempData["ErrorMessage"] = response.ErrorMessage;
                return View(new PostListViewModel());
            }

            var paged = response.Data!;
            var viewModel = new PostListViewModel
            {
                Items = paged.Items,
                PageIndex = paged.PageIndex,
                PageSize = paged.PageSize,
                TotalCount = paged.TotalCount,
                TotalPages = paged.TotalPages,
                HasPreviousPage = paged.HasPreviousPage,
                HasNextPage = paged.HasNextPage,
                AuthorId = query.AuthorId,
                Title = query.Title,
                Date = query.Date,
                SortBy = query.SortBy,
                PostStatus = query.PostStatus
            };
           
            if (query.AuthorId.HasValue)
                viewModel.AuthorName = await GetAuthorNameAsync(query.AuthorId.Value);

            return View(viewModel);
        }

        private async Task<string?> GetAuthorNameAsync(int authorId)
        {
            if (GetCurrentUserId() == authorId)
            {
                var mine = await userProfileApiClient.GetMyProfileAsync();
                return mine.IsSuccess ? mine.Data?.UserName : null;
            }
            var pub = await userProfileApiClient.GetPublicProfileAsync(authorId);
            return pub.IsSuccess ? pub.Data?.UserName : null;
        }

        // GET: /Posts/Details/5
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var response = await postsApiClient.GetPostByIdAsync(id);
            if (!response.IsSuccess)
            {
                TempData["ErrorMessage"] = response.ErrorMessage;
                return RedirectToAction("Index");
            }

            var viewModel = mapper.Map<PostDetailsViewModel>(response.Data);

            var imagesResponse = await postsApiClient.GetImagesAsync(id);
            if (imagesResponse.IsSuccess)
                viewModel.Images = imagesResponse.Data ?? Enumerable.Empty<GetPostImageDto>();

            var currentUserId = GetCurrentUserId();
            viewModel.IsOwner = currentUserId.HasValue && currentUserId == viewModel.AuthorId;
            viewModel.IsAdmin = User.IsInRole("Admin");
            viewModel.CanEdit = viewModel.IsOwner;
            viewModel.CanDelete = viewModel.IsOwner;
            viewModel.CanSubmit = viewModel.IsOwner && viewModel.Status == "Draft";
            viewModel.CanModerate = viewModel.IsAdmin && viewModel.Status == "PendingApproval";
            var respons = await likeApiClient.GetLikesAsync(id);

            var comments = await commentApiClient.GetCommentsAsync(id);
            viewModel.Comments = comments.Data ?? [];

            if (User.Identity?.IsAuthenticated == true &&viewModel.Status== "Approved")
            {
                viewModel.IsLiked = await likeApiClient.IsLikedAsync(id);
                var myRating = await rateApiClient.GetMyRatingAsync(id);

                viewModel.MyRating = myRating.Data;
            }
            else
            {
                viewModel.IsLiked = false;
            }
            //viewModel.RatingCount 
            viewModel.LikesCount = respons.Data;

            return View(viewModel);
        }

        // GET: /Posts/Create
        [HttpGet]
        [Authorize(Roles = "Author")]
        public async Task<IActionResult> Create()
        {
            var response = await postsApiClient.CreatePostAsync(new CreatePostDto("Untitled draft", string.Empty, null));
            if (!response.IsSuccess)
            {
                TempData["ErrorMessage"] = response.ErrorMessage ?? "Could not start a new post.";
                return RedirectToAction("Index");
            }

            return RedirectToAction("Edit", new { id = response.Data!.Id });
        }

        private async Task<IEnumerable<SelectListItem>> GetAvailableCategoriesAsync()
        {
            var response = await categoryApiClient.GetAllAsync();

            if (response.IsSuccess && response.Data != null)
            {
                return response.Data.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                });
            }

            return new List<SelectListItem>();
        }

        // GET/POST: /Posts/Edit/5
        [HttpGet]
        [Authorize(Roles = "Author")]
        public async Task<IActionResult> Edit(int id)
        {
            var response = await postsApiClient.GetPostByIdAsync(id);
            if (!response.IsSuccess)
            {
                TempData["ErrorMessage"] = response.ErrorMessage;
                return RedirectToAction("Details", new { id });
            }

            if (response.Data!.AuthorId != GetCurrentUserId())
            {
                TempData["ErrorMessage"] = "You can only edit your own posts.";
                return RedirectToAction("Details", new { id });
            }

            var viewModel = mapper.Map<PostFormViewModel>(response.Data);

            viewModel.AvailableCategories = await GetAvailableCategoriesAsync();

            var imagesResponse = await postsApiClient.GetImagesAsync(id);
            if (imagesResponse.IsSuccess)
                viewModel.Images = imagesResponse.Data ?? Enumerable.Empty<GetPostImageDto>();

            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Author")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PostFormViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                viewModel.AvailableCategories = await GetAvailableCategoriesAsync();
                return View(viewModel);
            }

            var dto = mapper.Map<UpdatePostDto>(viewModel);
            var response = await postsApiClient.UpdatePostAsync(id, dto);

            if (!response.IsSuccess)
            {
                foreach (var error in response.Errors ?? new List<string>())
                    ModelState.AddModelError(string.Empty, error);
                viewModel.AvailableCategories = await GetAvailableCategoriesAsync();
                return View(viewModel);
            }

            TempData["SuccessMessage"] = "Post updated.";
            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        [Authorize(Roles = "Author")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await postsApiClient.DeletePostAsync(id);
            if (!response.IsSuccess)
            {
                TempData["ErrorMessage"] = response.ErrorMessage ?? "Could not delete this post.";
                return RedirectToAction("Details", new { id });
            }

            TempData["SuccessMessage"] = "Post deleted.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [Authorize(Roles = "Author")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(int id)
        {
            var response = await postsApiClient.SubmitPostAsync(id);
            TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
                response.IsSuccess ? "Post submitted for review." : (response.ErrorMessage ?? "Could not submit this post.");
            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var response = await postsApiClient.ApprovePostAsync(id);
            TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
                response.IsSuccess ? "Post approved and published." : (response.ErrorMessage ?? "Could not approve this post.");
            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var response = await postsApiClient.RejectPostAsync(id);
            TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
                response.IsSuccess ? "Post rejected." : (response.ErrorMessage ?? "Could not reject this post.");
            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        [Authorize(Roles = "Author")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadImage(int postId, IFormFile? image)
        {
            if (image is null || image.Length == 0)
            {
                TempData["ErrorMessage"] = "Please choose an image to upload.";
                return RedirectToAction("Edit", new { id = postId });
            }

            var response = await postsApiClient.UploadImageAsync(postId, image);
            TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
                response.IsSuccess ? "Image uploaded." : (response.ErrorMessage ?? "Could not upload image.");
            return RedirectToAction("Edit", new { id = postId });
        }

        [HttpPost]
        [Authorize(Roles = "Author")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadEditorImage(int postId, IFormFile image)
        {
            var response = await postsApiClient.UploadImageAsync(postId, image);
            if (!response.IsSuccess)
                return BadRequest(response.ErrorMessage ?? "Upload failed.");

            return Json(new { url = response.Data });
        }

        [HttpPost]
        [Authorize(Roles = "Author")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteImage(int imageId, int postId)
        {
            var response = await postsApiClient.DeleteImageAsync(imageId);
            return response.IsSuccess
                ? Ok()
                : BadRequest(response.ErrorMessage ?? "Could not remove image.");
        }
    }
}