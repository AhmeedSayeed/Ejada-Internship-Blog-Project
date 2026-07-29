using Contract;
using System.Net.Http.Headers;
using Web.Helpers;

namespace Web.ApiClients
{
    public class PostsApiClient(HttpClient httpClient) : BaseApiClient, IPostsApiClient
    {
        private string ApiRoot => httpClient.BaseAddress!.ToString();

        public async Task<ApiResponse<PagedResult<PostDto>>> GetPostsAsync(PostQueryDto query)
        {
            var response = await httpClient.GetAsync($"api/posts{BuildQueryString(query)}");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<PagedResult<PostDto>>();
                return new ApiResponse<PagedResult<PostDto>> { IsSuccess = true, Data = data };
            }
            return await HandleError<PagedResult<PostDto>>(response);
        }

        public async Task<ApiResponse<PostDetailsDto>> GetPostByIdAsync(int id)
        {
            var response = await httpClient.GetAsync($"api/posts/{id}");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<PostDetailsDto>();
                if (data is not null)
                {
                    data = data with
                    {
                        AuthorProfileImageUrl = MediaUrlHelper.Resolve(data.AuthorProfileImageUrl, ApiRoot),
                        ReviewedByAdminProfileImageUrl = MediaUrlHelper.Resolve(data.ReviewedByAdminProfileImageUrl, ApiRoot)
                    };
                }
                return new ApiResponse<PostDetailsDto> { IsSuccess = true, Data = data };
            }
            return await HandleError<PostDetailsDto>(response);
        }

        public async Task<ApiResponse<PostDto>> CreatePostAsync(CreatePostDto dto)
        {
            var response = await httpClient.PostAsJsonAsync("api/posts", dto);
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<PostDto>();
                return new ApiResponse<PostDto> { IsSuccess = true, Data = data };
            }
            return await HandleError<PostDto>(response);
        }

        public async Task<ApiResponse<PostDto>> UpdatePostAsync(int id, UpdatePostDto dto)
        {
            var response = await httpClient.PutAsJsonAsync($"api/posts/{id}", dto);
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<PostDto>();
                return new ApiResponse<PostDto> { IsSuccess = true, Data = data };
            }
            return await HandleError<PostDto>(response);
        }

        public async Task<ApiResponse> DeletePostAsync(int id)
        {
            var response = await httpClient.DeleteAsync($"api/posts/{id}");
            if (response.IsSuccessStatusCode)
                return new ApiResponse { IsSuccess = true };
            var error = await HandleError<object>(response);
            return new ApiResponse { IsSuccess = false, ErrorMessage = error.ErrorMessage, Errors = error.Errors };
        }

        public async Task<ApiResponse<PostDto>> SubmitPostAsync(int id) => await PutNoBody(id, "Submit");
        public async Task<ApiResponse<PostDto>> ApprovePostAsync(int id) => await PutNoBody(id, "Approve");
        public async Task<ApiResponse<PostDto>> RejectPostAsync(int id) => await PutNoBody(id, "Reject");

        private async Task<ApiResponse<PostDto>> PutNoBody(int id, string action)
        {
            var response = await httpClient.PutAsync($"api/posts/{id}/{action}", null);
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<PostDto>();
                return new ApiResponse<PostDto> { IsSuccess = true, Data = data };
            }
            return await HandleError<PostDto>(response);
        }

        public async Task<ApiResponse<string>> UploadImageAsync(int postId, IFormFile file)
        {
            using var stream = file.OpenReadStream();
            using var streamContent = new StreamContent(stream);
            streamContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

            using var content = new MultipartFormDataContent
            {
                { new StringContent(postId.ToString()), "PostId" },
                { streamContent, "ImageFile", file.FileName }
            };

            var response = await httpClient.PostAsync("api/posts/images", content);
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<UploadImageResponseDto>();
                return new ApiResponse<string> { IsSuccess = true, Data = MediaUrlHelper.Resolve(data?.ImageUrl, ApiRoot) };
            }
            return await HandleError<string>(response);
        }

        public async Task<ApiResponse<IEnumerable<GetPostImageDto>>> GetImagesAsync(int postId)
        {
            var response = await httpClient.GetAsync($"api/posts/{postId}/Images");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<IEnumerable<GetPostImageDto>>();
                var resolved = data?.Select(i => i with { ImageUrl = MediaUrlHelper.Resolve(i.ImageUrl, ApiRoot) ?? i.ImageUrl }).ToList();
                return new ApiResponse<IEnumerable<GetPostImageDto>> { IsSuccess = true, Data = resolved };
            }
            return await HandleError<IEnumerable<GetPostImageDto>>(response);
        }

        public async Task<ApiResponse> DeleteImageAsync(int imageId)
        {
            var response = await httpClient.DeleteAsync($"api/posts/{imageId}/Images");
            if (response.IsSuccessStatusCode)
                return new ApiResponse { IsSuccess = true };
            var error = await HandleError<object>(response);
            return new ApiResponse { IsSuccess = false, ErrorMessage = error.ErrorMessage, Errors = error.Errors };
        }

        public async Task<ApiResponse<double>> GetAvgRatingAsync(int postId)
        {
            var response = await httpClient.GetAsync($"api/posts/{postId}/Rating");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<double>();
                return new ApiResponse<double> { IsSuccess = true, Data = data };
            }
            return await HandleError<double>(response);
        }

        private static string BuildQueryString(PostQueryDto query)
        {
            var parts = new List<string> { $"page={query.Page}", $"pageSize={query.PageSize}" };
            if (query.AuthorId.HasValue) parts.Add($"authorId={query.AuthorId.Value}");
            if (!string.IsNullOrWhiteSpace(query.Title)) parts.Add($"title={Uri.EscapeDataString(query.Title)}");
            if (query.Date.HasValue) parts.Add($"date={query.Date.Value:yyyy-MM-dd}");
            if (!string.IsNullOrWhiteSpace(query.SortBy)) parts.Add($"sortBy={Uri.EscapeDataString(query.SortBy)}");
            if (!string.IsNullOrWhiteSpace(query.PostStatus)) parts.Add($"postStatus={Uri.EscapeDataString(query.PostStatus)}");
            return "?" + string.Join("&", parts);
        }
    }
}
