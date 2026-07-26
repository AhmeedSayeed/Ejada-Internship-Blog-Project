using Contract;

namespace Web.ViewModel
{
    public class UserListViewModel
    {
        public string PageTitle { get; set; } = string.Empty;
        public IEnumerable<UserSummaryDto> Users { get; set; } = new List<UserSummaryDto>();
    }
}
