using API.Domain.Enums;

namespace API.Application.DTOs;

public record PostQueryDto(
    int Page = 1,
    int PageSize = 10,
    int? AuthorId = null,
    string? Title = null,
    DateOnly? Date = null,
    string? SortBy = "recent",
    PostStatus? PostStatus = null
);