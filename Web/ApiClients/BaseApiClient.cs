using Contract;
using System.Text.Json;

namespace Web.ApiClients
{
    public class BaseApiClient
    {
        public async Task<ApiResponse<T>> HandleError<T>(HttpResponseMessage response)
        {
            try
            {
                var error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
                return new ApiResponse<T>
                {
                    IsSuccess = false,
                    ErrorMessage = error?.Title ?? "Something went wrong.",
                    Errors = error?.Errors?.Any() == true ? error.Errors : new[] { $"HTTP {(int)response.StatusCode}" }
                };
            }
            catch (JsonException)
            {
                return new ApiResponse<T> { IsSuccess = false, ErrorMessage = $"HTTP {(int)response.StatusCode}", Errors = Array.Empty<string>() };
            }
        }
    }
}
