using API.Domain.Enums;

namespace Infrastructure.Specifications.Posts;

public class PendingPostsSpecification : BaseSpecification<Post>
{
    public PendingPostsSpecification()
    {
        AddCriteria(p => p.Status == PostStatus.PendingApproval);
        ApplyOrderBy(p => p.SubmittedAt!);
    }
}