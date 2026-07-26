namespace Blog_Project.Application.DTOs;

public record PostQueryDto(
    int Page = 1,
    int PageSize = 10,
    string? Title = null,
    DateOnly? Date = null,
    string? SortBy = "recent"
);