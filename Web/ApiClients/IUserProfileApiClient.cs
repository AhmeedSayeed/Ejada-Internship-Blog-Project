using Contract;

namespace Web.ApiClients
{
    public interface IUserProfileApiClient
    {
        Task<ApiResponse<MyProfileResponseDto>> GetMyProfileAsync();
        Task<ApiResponse> UpdateMyProfileAsync(UpdateProfileDto request);
        Task<ApiResponse<string>> UpdateProfileImageAsync(IFormFile file);
        Task<ApiResponse<PublicProfileResponseDto>> GetPublicProfileAsync(int id);
        Task<ApiResponse> FollowUserAsync(int id);
        Task<ApiResponse> UnfollowUserAsync(int id);
        Task<ApiResponse<IEnumerable<FollowDetailsDto>>> GetFollowingAsync();
        Task<ApiResponse<IEnumerable<FollowDetailsDto>>> GetFollowersAsync(int id);
    }
}
