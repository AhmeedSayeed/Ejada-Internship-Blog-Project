using Contract;

namespace Web.ViewModel
{
    public class MyProfileViewModel
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public string? ProfileImageUrl { get; set; }
        public IEnumerable<PostDto>? Posts { get; set; } = new List<PostDto>();
        public DateTime CreatedAt { get; set; }

        public int FollowersCount { get; set; }
        public int FollowingCount { get; set; }
    }
}
