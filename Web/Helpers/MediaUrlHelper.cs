namespace Web.Helpers
{
    public static class MediaUrlHelper
    {
        public static string? Resolve(string? relativeUrl, string apiRoot)
        {
            if (string.IsNullOrEmpty(relativeUrl)) return null;
            if (relativeUrl.StartsWith("http")) return relativeUrl; // already absolute — defensive
            return $"{apiRoot.TrimEnd('/')}{relativeUrl}";
        }
    }
}
