using System;
using System.Collections.Generic;
using System.Text;

namespace Contract;

public record CreateCommentDto(string Content, int? ParentCommentId);
public record UpdateCommentDto(string Content);
public record UpdateCommentStatusDto(string Status);
public record CommentDetailsDto(
    int Id, string Content, int PostId, int UserId,
    string UserName, string? UserProfileImageUrl,
    int? ParentCommentId, DateTime CreatedAt
);
