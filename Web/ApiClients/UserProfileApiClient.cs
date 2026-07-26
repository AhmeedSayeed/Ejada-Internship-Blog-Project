using Contract;
using System.Net.Http.Headers;
using Web.Helpers;

namespace Web.ApiClients
{
    public class UserProfileApiClient(HttpClient httpClient) : BaseApiClient, IUserProfileApiClient
    {
        private string ApiRoot => httpClient.BaseAddress!.ToString();

        public async Task<ApiResponse<MyProfileResponseDto>> GetMyProfileAsync()
        {
            var response = await httpClient.GetAsync("api/users/me");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<MyProfileResponseDto>();
                if (data is not null)
                    data = data with { ProfileImageUrl = MediaUrlHelper.Resolve(data.ProfileImageUrl, ApiRoot) };
                return new ApiResponse<MyProfileResponseDto> { IsSuccess = true, Data = data };
            }

            return await HandleError<MyProfileResponseDto>(response);
        }

        public async Task<ApiResponse> UpdateMyProfileAsync(UpdateProfileDto request)
        {
            var response = await httpClient.PutAsJsonAsync("api/users/me", request);

            if (response.IsSuccessStatusCode)
                return new ApiResponse { IsSuccess = true };

            var error = await HandleError<object>(response);
            return new ApiResponse { IsSuccess = false, ErrorMessage = error.ErrorMessage, Errors = error.Errors };
        }

        public async Task<ApiResponse<string>> UpdateProfileImageAsync(IFormFile file)
        {
            using var stream = file.OpenReadStream();
            using var streamContent = new StreamContent(stream);
            streamContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

            using var content = new MultipartFormDataContent();
            content.Add(streamContent, "file", file.FileName);

            var response = await httpClient.PostAsync("api/users/me/profile-image", content);
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<ProfileImageResponseDto>();
                var resolvedUrl = MediaUrlHelper.Resolve(data?.Url, ApiRoot);
                return new ApiResponse<string> { IsSuccess = true, Data = resolvedUrl };
            }

            return await HandleError<string>(response);
        }

        public async Task<ApiResponse<PublicProfileResponseDto>> GetPublicProfileAsync(int id)
        {
            var response = await httpClient.GetAsync($"api/users/{id}");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<PublicProfileResponseDto>();
                if (data is not null)
                    data = data with { ProfileImageUrl = MediaUrlHelper.Resolve(data.ProfileImageUrl, ApiRoot) };
                return new ApiResponse<PublicProfileResponseDto> { IsSuccess = true, Data = data };
            }

            return await HandleError<PublicProfileResponseDto>(response);
        }

        public async Task<ApiResponse> FollowUserAsync(int id)
        {
            var response = await httpClient.PostAsync($"api/users/{id}/follow", new StringContent(string.Empty));

            if (response.IsSuccessStatusCode)
                return new ApiResponse { IsSuccess = true };

            var error = await HandleError<object>(response);
            return new ApiResponse { IsSuccess = false, ErrorMessage = error.ErrorMessage, Errors = error.Errors };
        }

        public async Task<ApiResponse> UnfollowUserAsync(int id)
        {
            var response = await httpClient.DeleteAsync($"api/users/{id}/follow");

            if (response.IsSuccessStatusCode)
                return new ApiResponse { IsSuccess = true };

            var error = await HandleError<object>(response);
            return new ApiResponse { IsSuccess = false, ErrorMessage = error.ErrorMessage, Errors = error.Errors };
        }

        public async Task<ApiResponse<IEnumerable<UserSummaryDto>>> GetFollowingAsync()
        {
            var response = await httpClient.GetAsync("api/users/me/following");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<IEnumerable<UserSummaryDto>>();
                return new ApiResponse<IEnumerable<UserSummaryDto>> { IsSuccess = true, Data = ResolveImageUrls(data) };
            }

            return await HandleError<IEnumerable<UserSummaryDto>>(response);
        }

        public async Task<ApiResponse<IEnumerable<UserSummaryDto>>> GetFollowingForUserAsync(int id)
        {
            var response = await httpClient.GetAsync($"api/users/{id}/following");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<IEnumerable<UserSummaryDto>>();
                return new ApiResponse<IEnumerable<UserSummaryDto>> { IsSuccess = true, Data = ResolveImageUrls(data) };
            }

            return await HandleError<IEnumerable<UserSummaryDto>>(response);
        }

        public async Task<ApiResponse<IEnumerable<UserSummaryDto>>> GetFollowersAsync(int id)
        {
            var response = await httpClient.GetAsync($"api/users/{id}/followers");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<IEnumerable<UserSummaryDto>>();
                return new ApiResponse<IEnumerable<UserSummaryDto>> { IsSuccess = true, Data = ResolveImageUrls(data) };
            }

            return await HandleError<IEnumerable<UserSummaryDto>>(response);
        }

        private IEnumerable<UserSummaryDto>? ResolveImageUrls(IEnumerable<UserSummaryDto>? users)
        {
            if (users is null) return users;
            return users
                .Select(u => u with { ProfileImageUrl = MediaUrlHelper.Resolve(u.ProfileImageUrl, ApiRoot) })
                .ToList();
        }
    }
}