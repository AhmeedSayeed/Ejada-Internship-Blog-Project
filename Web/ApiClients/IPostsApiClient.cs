using Contract;

namespace Web.ApiClients
{
    public interface IPostsApiClient
    {
        Task<ApiResponse<PagedResult<PostDto>>> GetPostsAsync(PostQueryDto query);
        Task<ApiResponse<PostDetailsDto>> GetPostByIdAsync(int id);
        Task<ApiResponse<PostDto>> CreatePostAsync(CreatePostDto dto);
        Task<ApiResponse<PostDto>> UpdatePostAsync(int id, UpdatePostDto dto);
        Task<ApiResponse> DeletePostAsync(int id);
        Task<ApiResponse<PostDto>> SubmitPostAsync(int id);
        Task<ApiResponse<PostDto>> ApprovePostAsync(int id);
        Task<ApiResponse<PostDto>> RejectPostAsync(int id);
        Task<ApiResponse<string>> UploadImageAsync(int postId, IFormFile file);
        Task<ApiResponse<IEnumerable<GetPostImageDto>>> GetImagesAsync(int postId);
        Task<ApiResponse> DeleteImageAsync(int imageId);
        Task<ApiResponse<double>> GetAvgRatingAsync(int postId);
    }
}
