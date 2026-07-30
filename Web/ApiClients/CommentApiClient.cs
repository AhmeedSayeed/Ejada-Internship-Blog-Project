using Contract;
using System.Net.Http.Json;

namespace Web.ApiClients
{
    public class CommentApiClient(HttpClient httpClient)
        : BaseApiClient, ICommentApiClient
    {
        public async Task<ApiResponse<CreateCommentDto>> CreateCommentAsync(int postId, string content)
        {
            var dto = new CreateCommentDto(content,null);

            var response = await httpClient.PostAsJsonAsync(
                $"api/Comments/{postId}/comments", dto);

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<CreateCommentDto>();

                return new ApiResponse<CreateCommentDto>
                {
                    IsSuccess = true,
                    Data = data
                };
            }

            return await HandleError<CreateCommentDto>(response);
        }

        public async Task<ApiResponse<bool>> DeleteCommentAsync(int commentId)
        {
            var response = await httpClient.DeleteAsync(
                $"api/Comments/{commentId}");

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

        public async Task<ApiResponse<List<CommentDetailsDto>>> GetCommentsAsync(int postId)
        {
            var response = await httpClient.GetAsync(
                $"api/Comments/{postId}/comments");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<List<CommentDetailsDto>>();

                return new ApiResponse<List<CommentDetailsDto>>
                {
                    IsSuccess = true,
                    Data = data
                };
            }

            return await HandleError<List<CommentDetailsDto>>(response);
        }
    }
}