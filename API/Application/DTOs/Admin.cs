namespace API.Application.DTOs;

public record DashboardStatsDto(
    int TotalPosts,
    int PendingCount,
    int ApprovedCount,
    int RejectedCount,
    IEnumerable<PostDto> RecentPosts
);

public record AdminUserSummaryDto(
    int UserId,
    string UserName,
    string Email,
    string Role,
    bool IsSuspended,
    DateTime CreatedAt
);

public record ChangeUserRoleDto(string Role);
