using Contract;

namespace Web.ViewModel
{
    public class PostDetailsViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int AuthorId { get; set; }
        public string AuthorUserName { get; set; } = string.Empty;
        public string? AuthorProfileImageUrl { get; set; }
        public int? ReviewedByAdminId { get; set; }
        public string? ReviewedByAdminUserName { get; set; }
        public int ViewCount { get; set; }
        public double AvgRating { get; set; }
        public int RatingCount { get; set; }
        public int? MyRating { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime? SubmittedAt { get; set; }
        public DateTime? PublishedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastUpdatedAt { get; set; }
        public IEnumerable<GetPostImageDto> Images { get; set; } = new List<GetPostImageDto>();
        public List<CommentDetailsDto> Comments { get; set; } = [];
        public int LikesCount { get; set; } = 0;
        public bool IsLiked { get; set; } = false;

        public bool IsOwner { get; set; }
        public bool IsAdmin { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanSubmit { get; set; }
        public bool CanModerate { get; set; }
    }
}
