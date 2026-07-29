using API.Domain.Constants;
using API.Domain.Enums;
using API.Domain.Models;
using API.Application.DTOs;
using Infrastructure.Repository;
using Infrastructure.Specifications.Posts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace API.Application.Services
{
    public class PostService : IPostService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;

        public PostService(UserManager<ApplicationUser> userManager, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _userManager = userManager;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<PostDto> CreatePostAsync(CreatePostDto postDto, int authorId)
        {
            var post = _mapper.Map<Post>(postDto);

            var author = await _userManager.FindByIdAsync(authorId.ToString());
            if (author == null)
                throw new Exception(ErrorMessages.AuthorNotFound);

            if (postDto.CategoryId.HasValue)
            {
                var category = await _unitOfWork.Repository<Category, int>()
                    .GetByIdAsync(postDto.CategoryId.Value);

                if (category == null)
                    throw new Exception(ErrorMessages.CategoryNotFound);
            }

            post.AuthorId = authorId;
            post.CreatedAt = DateTime.UtcNow;
            post.LastUpdatedAt = DateTime.UtcNow;
            post.Status = PostStatus.Draft;
            post.SubmittedAt = null;

            var value = await _unitOfWork.Repository<Post, int>()
                .AddAsync(post);

            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PostDto>(post);
        }

        public async Task<PostDto?> UpdatePostAsync(int PostId, UpdatePostDto postDto, int userId)
        {
            if (postDto.CategoryId.HasValue)
            {
                var category = await _unitOfWork.Repository<Category, int>()
                    .GetByIdAsync(postDto.CategoryId.Value);

                if (category == null)
                    throw new Exception("Category not found.");
            }

            var post = await _unitOfWork.Repository<Post, int>()
                .GetByIdAsync(PostId);

            if (post == null)
                throw new Exception(ErrorMessages.PostNotFound);

            if (post.AuthorId != userId)
                throw new Exception(ErrorMessages.UnauthorizedPostUpdate);

            _mapper.Map(postDto, post);

            post.LastUpdatedAt = DateTime.UtcNow;

            _unitOfWork.Repository<Post, int>().Update(post);

            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PostDto>(post);
        }

        public async Task<bool> DeletePostAsync(int postId, int userId)
        {
            var post = await _unitOfWork.Repository<Post, int>()
                .GetByIdAsync(postId);

            if (post == null)
                throw new Exception(ErrorMessages.PostNotFound);

            if (post.AuthorId != userId)
                throw new Exception(ErrorMessages.UnauthorizedPostDelete);

            await _unitOfWork.Repository<Post, int>()
                .DeleteByIdAsync(postId);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<PostDto>> GetAllPostsAsync()
        {
            var posts = await _unitOfWork.Repository<Post, int>()
                .FindAsync(p => p.Status == PostStatus.Approved, includes: [p => p.Author, p => p.Category]);

            return _mapper.Map<IEnumerable<PostDto>>(posts);
        }

        public async Task<PostDetailsDto?> GetPostByIdAsync(int postId, bool isAdmin, int? requestingUserId)
        {
            var post = await _unitOfWork.Repository<Post, int>()
                .GetByIdAsync(postId, includes: [p => p.Author, p => p.Category]);

            if (post == null)
                throw new Exception(ErrorMessages.PostNotFound);

            bool isOwner = requestingUserId.HasValue && post.AuthorId == requestingUserId.Value;

            if (post.Status != PostStatus.Approved && !isOwner && !isAdmin)
                throw new Exception(ErrorMessages.PostNotFound);

            return _mapper.Map<PostDetailsDto>(post);
        }

        public async Task<IEnumerable<PostDto>> GetPostsByAuthorIdAsync(int AuthorId)
        {
            var posts = await _unitOfWork.Repository<Post, int>().FindAsync(p => p.AuthorId == AuthorId && p.Status == PostStatus.Approved, includes: [p => p.Author, p => p.Category]);

            return _mapper.Map<IEnumerable<PostDto>>(posts);
        }

        public async Task<IEnumerable<PostDto>> GetPostsByCategoryIdAsync(int CategoryId)
        {
            var posts = await _unitOfWork.Repository<Post, int>().FindAsync(p => p.CategoryId == CategoryId && p.Status == PostStatus.Approved, includes: [p => p.Author, p => p.Category]);

            return _mapper.Map<IEnumerable<PostDto>>(posts);
        }

        public async Task<PostDto?> SubmitPostAsync(int postId, int userId)
        {
            var post = await _unitOfWork.Repository<Post, int>()
                .FirstOrDefaultAsync(p => p.Id == postId && p.AuthorId == userId);

            if (post == null)
                throw new Exception(ErrorMessages.PostNotFound);

            if (post.Status != PostStatus.Draft)
                throw new Exception(ErrorMessages.DraftOnly);

            post.Status = PostStatus.PendingApproval;
            post.SubmittedAt = DateTime.UtcNow;

            _unitOfWork.Repository<Post, int>().Update(post);

            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PostDto>(post);
        }

        public async Task<PostDto?> ApprovePostAsync(int PostId, int UserId)
        {
            var post = await _unitOfWork.Repository<Post, int>()
                .FirstOrDefaultAsync(p => p.Id == PostId && p.Status == PostStatus.PendingApproval);
            if (post == null)
                throw new Exception(ErrorMessages.PostNotFound);

            post.Status = PostStatus.Approved;
            post.PublishedAt = DateTime.UtcNow;
            post.ReviewedByAdminId = UserId;
            _unitOfWork.Repository<Post, int>().Update(post);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<PostDto>(post);
        }

        public Task<IEnumerable<PostDto>> GetPostsByTagsAsync(int TagId)
        {
            throw new NotImplementedException();
        }

        public async Task<PostDto?> RejectPostAsync(int PostId, int UserId)
        {
            var post = await _unitOfWork.Repository<Post, int>()
                .FirstOrDefaultAsync(p => p.Id == PostId && p.Status == PostStatus.PendingApproval);
            if (post == null)
                throw new Exception(ErrorMessages.PostNotFound);

            post.Status = PostStatus.Rejected;
            post.ReviewedByAdminId = UserId;
            _unitOfWork.Repository<Post, int>().Update(post);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<PostDto>(post);
        }

        public async Task<PagedResult<PostDto>> GetPostsWithFilterAsync(PostQueryDto query)
        {
            var spec = new PostFilterSpecification(query);

            var posts = await _unitOfWork
                .Repository<Post, int>()
                .GetPagedAsync(query.Page, query.PageSize, spec, includes: [p => p.Author, p => p.Category, p => p.Likes]);

            return new PagedResult<PostDto>(
                _mapper.Map<List<PostDto>>(posts.Items),
                posts.TotalCount,
                posts.PageIndex,
                posts.PageSize);
        }
        public async Task<PagedResult<PostDto>> GetPendingPostsAsync(int page, int pageSize)
        {
            var spec = new PendingPostsSpecification();
            var posts = await _unitOfWork.Repository<Post, int>().GetPagedAsync(page, pageSize, spec, includes: [p => p.Author, p => p.Category]);
            return new PagedResult<PostDto>(
                _mapper.Map<List<PostDto>>(posts.Items),
                posts.TotalCount,
                posts.PageIndex,
                posts.PageSize);
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            var q = _unitOfWork.Repository<Post, int>().Query().Include(p => p.Author).Include(p => p.Category);
            var total = await q.CountAsync();
            var pending = await q.CountAsync(p => p.Status == PostStatus.PendingApproval);
            var approved = await q.CountAsync(p => p.Status == PostStatus.Approved);
            var rejected = await q.CountAsync(p => p.Status == PostStatus.Rejected);
            var recent = await q.OrderByDescending(p => p.CreatedAt).Take(10).ToListAsync();

            return new DashboardStatsDto(total, pending, approved, rejected, _mapper.Map<List<PostDto>>(recent));
        }
    }
}