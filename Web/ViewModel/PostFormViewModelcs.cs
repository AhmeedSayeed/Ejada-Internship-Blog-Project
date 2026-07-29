using System.ComponentModel.DataAnnotations;
using Contract;

namespace Web.ViewModel
{
    public class PostFormViewModel
    {
        public int? Id { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 3)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.MultilineText)]
        public string Content { get; set; } = string.Empty;

        public int? CategoryId { get; set; }

        public IEnumerable<GetPostImageDto> Images { get; set; } = new List<GetPostImageDto>();
    }
}
