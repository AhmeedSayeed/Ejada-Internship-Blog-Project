
using Contract;

namespace Web.ApiClients
{
    public interface IRateApiClient
    {
        Task<ApiResponse<RatingDetailsDto>> RateAsync(int postId, int value);

        Task<ApiResponse<bool>> DeleteRatingAsync(int postId);

        Task<ApiResponse<int?>> GetMyRatingAsync(int postId);
        Task<ApiResponse<RatingDetailsDto>> UpdateRatingAsync(int postId, int value);
    }
}
