using Contract;

namespace Web.ApiClients
{
    public class AdminApiClient(HttpClient httpClient) : BaseApiClient, IAdminApiClient
    {
        public async Task<ApiResponse<DashboardStatsDto>> GetStatsAsync()
        {
            var response = await httpClient.GetAsync("api/admin/dashboard/stats");
            if (response.IsSuccessStatusCode)
                return new ApiResponse<DashboardStatsDto> { IsSuccess = true, Data = await response.Content.ReadFromJsonAsync<DashboardStatsDto>() };
            return await HandleError<DashboardStatsDto>(response);
        }

        public async Task<ApiResponse<PagedResult<PostDto>>> GetPendingPostsAsync(int page = 1, int pageSize = 10)
        {
            var response = await httpClient.GetAsync($"api/admin/posts/pending?page={page}&pageSize={pageSize}");
            if (response.IsSuccessStatusCode)
                return new ApiResponse<PagedResult<PostDto>> { IsSuccess = true, Data = await response.Content.ReadFromJsonAsync<PagedResult<PostDto>>() };
            return await HandleError<PagedResult<PostDto>>(response);
        }

        public async Task<ApiResponse<List<AdminUserSummaryDto>>> GetUsersAsync()
        {
            var response = await httpClient.GetAsync("api/admin/users");
            if (response.IsSuccessStatusCode)
                return new ApiResponse<List<AdminUserSummaryDto>> { IsSuccess = true, Data = await response.Content.ReadFromJsonAsync<List<AdminUserSummaryDto>>() };
            return await HandleError<List<AdminUserSummaryDto>>(response);
        }

        public async Task<ApiResponse> SuspendUserAsync(int id, bool suspend)
        {
            var response = await httpClient.PutAsync($"api/admin/users/{id}/suspend?suspend={suspend}", null);
            if (response.IsSuccessStatusCode) return new ApiResponse { IsSuccess = true };
            var error = await HandleError<object>(response);
            return new ApiResponse { IsSuccess = false, ErrorMessage = error.ErrorMessage, Errors = error.Errors };
        }

        public async Task<ApiResponse> ChangeRoleAsync(int id, string role)
        {
            var response = await httpClient.PutAsJsonAsync($"api/admin/users/{id}/role", new ChangeUserRoleDto(role));
            if (response.IsSuccessStatusCode) return new ApiResponse { IsSuccess = true };
            var error = await HandleError<object>(response);
            return new ApiResponse { IsSuccess = false, ErrorMessage = error.ErrorMessage, Errors = error.Errors };
        }
    }
}
