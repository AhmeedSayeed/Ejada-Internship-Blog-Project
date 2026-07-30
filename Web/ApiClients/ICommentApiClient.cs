using Contract;

namespace Web.ApiClients
{
    public interface ICommentApiClient
    {
        Task<ApiResponse<CreateCommentDto>> CreateCommentAsync(int postId, string content);

        Task<ApiResponse<bool>> DeleteCommentAsync(int commentId);

        Task<ApiResponse<List<CommentDetailsDto>>> GetCommentsAsync(int postId);
    }
}
