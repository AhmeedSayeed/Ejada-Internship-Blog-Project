using Contract;

namespace Web.ApiClients
{
    public interface ICategoryApiClient
    {
        // Retrieves the full list of categories for the dropdowns.
        Task<ApiResponse<IEnumerable<CategoryDto>>> GetAllAsync();
    }
}