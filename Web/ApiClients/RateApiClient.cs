using Contract;
using System.Net.Http.Json;

namespace Web.ApiClients
{
    public class RateApiClient(HttpClient httpClient)
        : BaseApiClient, IRateApiClient
    {
        public async Task<ApiResponse<RatingDetailsDto>> RateAsync(int postId, int value)
        {
            var dto = new CreateRatingDto(value);
            

            var response = await httpClient.PostAsJsonAsync(
                $"api/Rating/{postId}/Rating", dto);

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content
                    .ReadFromJsonAsync<RatingDetailsDto>();

                return new ApiResponse<RatingDetailsDto>
                {
                    IsSuccess = true,
                    Data = data
                };
            }

            return await HandleError<RatingDetailsDto>(response);
        }

        public async Task<ApiResponse<bool>> DeleteRatingAsync(int postId)
        {
            var response = await httpClient.DeleteAsync(
                $"api/Rating/{postId}/Rating");

            if (response.IsSuccessStatusCode)
            {
                return new ApiResponse<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }

            return await HandleError<bool>(response);
        }

        public async Task<ApiResponse<int?>> GetMyRatingAsync(int postId)
        {
            var response = await httpClient.GetAsync(
                $"api/Rating/{postId}/Rating");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<RatingDetailsDto>();

                return new ApiResponse<int?>
                {
                    IsSuccess = true,
                    Data = data?.Score
                };
            }

            return await HandleError<int?>(response);
        }
        public async Task<ApiResponse<RatingDetailsDto>> UpdateRatingAsync(int postId, int value)
        {
            var dto = new UpdateRatingDto(value);
           

            var response = await httpClient.PutAsJsonAsync(
                $"api/Rating/{postId}/Rating", dto);

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<RatingDetailsDto>();

                return new ApiResponse<RatingDetailsDto>
                {
                    IsSuccess = true,
                    Data = data
                };
            }

            return await HandleError<RatingDetailsDto>(response);
        }

    }
}