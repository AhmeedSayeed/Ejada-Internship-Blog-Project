
namespace API.Application.Services
{
    public class CategoryService(IUnitOfWork unitOfWork, IMapper mapper) : ICategoryService
    {
        public async Task<Result<IEnumerable<CategoryDto>>> GetCategoriesAsync()
        {
            var result = await unitOfWork.Repository<Category, int>().GetAllAsync();
            var dtos = result.Select(c => mapper.Map<CategoryDto>(c)).ToList();
            return Result<IEnumerable<CategoryDto>>.Success(dtos);
        }
    }
}
