using API.Application.DTOs;
using API.Domain.Enums;
using API.Domain.Models;
using Blog_Project.Application.DTOs;
using Infrastructure.Specifications;

namespace Infrastructure.Specifications.Posts;

public class PostFilterSpecification : BaseSpecification<Post>
{
    public PostFilterSpecification(PostQueryDto query)
    {
        AddCriteria(p =>
            p.Status == PostStatus.Approved &&
            (string.IsNullOrWhiteSpace(query.Title) || p.Title.Contains(query.Title)) &&
            (!query.Date.HasValue ||
             DateOnly.FromDateTime(p.CreatedAt) == query.Date.Value)
        );

        if (query.SortBy?.ToLower() == "rating")
        {
            ApplyOrderByDescending(p => p.AvgRating);
        }
        else
        {
            ApplyOrderByDescending(p => p.CreatedAt);
        }

       
    }
}