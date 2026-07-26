

using Blog_Project.Application.DTOs;
using Infrastructure.Repository;

namespace API.Application.Interfaces
{
    public interface IPostService
    {
        Task<PostDto> CreatePostAsync(CreatePostDto PostDto, int UserId);
        Task<PostDto?> UpdatePostAsync(int PostId, UpdatePostDto postDto, int userId);
        Task<bool> DeletePostAsync(int PostId, int UserId);
        Task<PostDetailsDto?> GetPostByIdAsync(int PostId);

        Task<PostDto?> SubmitPostAsync(int PostId, int UserId);
        Task<PostDto?> ApprovePostAsync(int PostId, int UserId);
        Task<PostDto?> RejectPostAsync(int PostId, int UserId);

        Task<IEnumerable<PostDto>> GetAllPostsAsync();

        Task<IEnumerable<PostDto>> GetPostsByAuthorIdAsync(int AuthorId);

        Task<IEnumerable<PostDto>> GetPostsByCategoryIdAsync(int CategoryId);
        Task<IEnumerable<PostDto>> GetPostsByTagsAsync(int TagId);
        Task<PagedResult<PostDto>> GetPostsWithFilterAsync(PostQueryDto query);
    }
}
