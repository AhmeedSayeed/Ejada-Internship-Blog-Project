using System;
using System.Collections.Generic;
using System.Text;

namespace Contract;

public record CreateRatingDto(int Score);
public record UpdateRatingDto(int Score);
public record RatingDetailsDto(
    int Id, int Score, int PostId, int UserId,
    string UserName, string? UserProfileImageUrl, DateTime CreatedAt
);