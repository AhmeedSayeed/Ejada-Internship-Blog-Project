using System.Text.RegularExpressions;

namespace Web.Helpers
{
    // "PendingApproval" -> "Pending Approval". Only affects display text —
    // CSS classes (status-@Model.Status.ToLower()) stay untouched.
    public static class StatusDisplay
    {
        public static string Format(string status) =>
            Regex.Replace(status, "(?<!^)([A-Z])", " $1");
    }
}
