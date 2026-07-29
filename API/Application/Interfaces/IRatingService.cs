namespace API.Application.Interfaces
{
    public interface IRatingService
    {
        Task<RatingDetailsDto> CreateRatingAsync(int postId, CreateRatingDto ratingDto, int userId);
        Task<RatingDetailsDto> UpdateRatingAsync(int postId, UpdateRatingDto ratingDto, int userId);
        Task<double> AvgRatingAsync(int postId);
        Task<List<RatingDetailsDto>> GetAuthorRatingsAsync(int userId);
        Task<bool> DeleteRatingAsync(int postId, int userId);
        Task<RatingDetailsDto> IsRatedAsync(int postId, int userId); 
    }
}
