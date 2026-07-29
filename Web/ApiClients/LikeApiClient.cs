
using Contract;
using System.Net.Http.Headers;
using Web.Helpers;
namespace Web.ApiClients
{
    public class LikeApiClient(HttpClient httpClient) : BaseApiClient, ILikeApiClient
    {
        public async Task<ApiResponse<LikeDetailsDto>> CreateLikeAsync(int postId)
        {
            var response = await httpClient.PostAsync(
                $"api/Likes/{postId}/Like",
                null);

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<LikeDetailsDto>();

                return new ApiResponse<LikeDetailsDto>
                {
                    IsSuccess = true,
                    Data = data
                };
            }

            return await HandleError<LikeDetailsDto>(response);
        }

        public async Task<ApiResponse<bool>> DeleteLikeAsync(int postId)
        {
            var response = await httpClient.DeleteAsync(
                $"api/Likes/{postId}/Like");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<bool>();

                return new ApiResponse<bool>
                {
                    IsSuccess = true,
                    Data = data
                };
            }

            return await HandleError<bool>(response);
        }

        public async Task<ApiResponse<int>> GetLikesAsync(int postId)
        {
            var response = await httpClient.GetAsync(
                $"api/Likes/{postId}/Likes");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<int>();

                return new ApiResponse<int>
                {
                    IsSuccess = true,
                    Data = data
                };
            }

            return await HandleError<int>(response);
        }
        public async Task<bool> IsLikedAsync(int postId)
        {
            var response = await httpClient.GetAsync($"api/Likes/{postId}/is-liked");

            var body = await response.Content.ReadAsStringAsync();

            Console.WriteLine(response.StatusCode);
            Console.WriteLine(body);
            return await httpClient.GetFromJsonAsync<bool>(
                $"api/Likes/{postId}/is-liked");
        }
    }
}
