using Web.ViewModel;

namespace Web.Helpers
{
    public class PostQueryRoute
    {
        public static Dictionary<string, string> Build(PostListViewModel model, int page)
        {
            var dict = new Dictionary<string, string> { { "Page", page.ToString() } };
            if (model.AuthorId.HasValue) dict["AuthorId"] = model.AuthorId.Value.ToString();
            if (!string.IsNullOrEmpty(model.Title)) dict["Title"] = model.Title;
            if (model.Date.HasValue) dict["Date"] = model.Date.Value.ToString("yyyy-MM-dd");
            if (!string.IsNullOrEmpty(model.SortBy)) dict["SortBy"] = model.SortBy;
            if (!string.IsNullOrEmpty(model.PostStatus)) dict["PostStatus"] = model.PostStatus;
            return dict;
        }
    }
}
