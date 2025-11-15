namespace ECommerce.Services.Interfaces;

public interface ICategoryService
{
    Task<Result<CategoryResponse>> AddAsync(CategoryRequest request, CancellationToken cancellationToken);
    Task<Result<CategoryResponse>> GetByIdAsync(int CategoryId, CancellationToken cancellationToken);
    Task<IEnumerable<CategoryResponse>> GetAllAsync(bool IncludeNotActive, CancellationToken cancellationToken);
    Task<Result> UpdateAsync(int CategoryId, CategoryRequest request, CancellationToken cancellationToken);
    Task<Result> ToggleStatusAsync(int CategoryId, CancellationToken cancellationToken);
}