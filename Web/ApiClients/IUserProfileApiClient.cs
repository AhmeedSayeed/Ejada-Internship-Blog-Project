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
        Task<ApiResponse<IEnumerable<UserSummaryDto>>> GetFollowingAsync();
        Task<ApiResponse<IEnumerable<UserSummaryDto>>> GetFollowingForUserAsync(int id);
        Task<ApiResponse<IEnumerable<UserSummaryDto>>> GetFollowersAsync(int id);
    }
}
