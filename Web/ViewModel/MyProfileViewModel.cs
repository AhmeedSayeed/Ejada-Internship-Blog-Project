using Contract;

namespace Web.ViewModel
{
    public class MyProfileViewModel
    {
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string? ProfileImageUrl { get; set; }
        public string? Bio { get; set; }
        public IEnumerable<PostDto>? Posts { get; set; } = new List<PostDto>();
        public int TotalPostsCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
