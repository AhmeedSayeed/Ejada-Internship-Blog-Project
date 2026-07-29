using Contract;

namespace Web.ApiClients
{
    public interface IAdminApiClient
    {
        Task<ApiResponse<DashboardStatsDto>> GetStatsAsync();
        Task<ApiResponse<PagedResult<PostDto>>> GetPendingPostsAsync(int page = 1, int pageSize = 10);
        Task<ApiResponse<List<AdminUserSummaryDto>>> GetUsersAsync();
        Task<ApiResponse> SuspendUserAsync(int id, bool suspend);
        Task<ApiResponse> ChangeRoleAsync(int id, string role);
    }
}
