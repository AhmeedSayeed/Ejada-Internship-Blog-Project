using Contract;

namespace Web.ViewModel
{
    public class PublicProfileViewModel
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? ProfileImageUrl { get; set; }
        public string? Bio { get; set; }
        public IEnumerable<PostDto>? Posts { get; set; } = new List<PostDto>();
        public int TotalPostsCount { get; set; }

        // Set explicitly by the controller after mapping — not part of the
        // API's PublicProfileResponseDto, since "am I following this person"
        // depends on who's asking, not on the profile itself.
        public bool IsFollowing { get; set; }
    }
}
