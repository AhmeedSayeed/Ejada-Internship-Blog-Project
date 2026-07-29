using Contract;

namespace Web.ViewModel
{
    public class PostListViewModel
    {
        public IReadOnlyList<PostDto> Items { get; set; } = new List<PostDto>();
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public bool HasPreviousPage { get; set; }
        public bool HasNextPage { get; set; }


        public int? AuthorId { get; set; }
        public string? AuthorName { get; set; }
        public string? Title { get; set; }
        public DateOnly? Date { get; set; }
        public string? SortBy { get; set; }
        public string? PostStatus { get; set; }
    }
}
