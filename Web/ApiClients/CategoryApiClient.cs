using Contract;

namespace Web.ApiClients
{
    public class CategoryApiClient(HttpClient httpClient) : BaseApiClient, ICategoryApiClient
    {
        public async Task<ApiResponse<IEnumerable<CategoryDto>>> GetAllAsync()
        {
            var response = await httpClient.GetAsync("api/category");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<IEnumerable<CategoryDto>>();
                return new ApiResponse<IEnumerable<CategoryDto>> { IsSuccess = true, Data = data };
            }

            return await HandleError<IEnumerable<CategoryDto>>(response);
        }
    }
}