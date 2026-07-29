using Contract;
using System.Net.Http.Headers;
using Web.Helpers;

namespace Web.ApiClients
{
    public interface ILikeApiClient
    {
        Task<ApiResponse<LikeDetailsDto>> CreateLikeAsync(int postId);
        Task<ApiResponse<bool>> DeleteLikeAsync(int postId);
        Task<ApiResponse<int>> GetLikesAsync(int postId);
        Task<bool> IsLikedAsync(int postId);
    }
}
