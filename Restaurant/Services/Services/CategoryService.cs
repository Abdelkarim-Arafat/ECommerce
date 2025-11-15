namespace ECommerce.Services.Services;

public class CategoryService(ICategoryRepo categoryRepo) : ICategoryService
{
    private readonly ICategoryRepo _categoryRepo = categoryRepo;

    public async Task<Result<CategoryResponse>> AddAsync(CategoryRequest request, CancellationToken cancellationToken = default)
    {
        var isExist = await _categoryRepo.ExistsByNameAsync(request.Name, cancellationToken);
        if (isExist) return Result.Failure<CategoryResponse>(CategoryErrors.DuplicatedCategory);

        var newCategory = new Category
        {
            Name = request.Name,
            Description = request.Description,
        };
        await _categoryRepo.AddAsync(newCategory, cancellationToken);

        return Result.Success(newCategory.Adapt<CategoryResponse>());
    }

    public async Task<Result<CategoryResponse>> GetByIdAsync(int CategoryId, CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepo.GetByIdAsync(CategoryId, cancellationToken);

        return category is null
            ? Result.Failure<CategoryResponse>(CategoryErrors.NotFound)
            : Result.Success(category.Adapt<CategoryResponse>());
    }
    
    public async Task<IEnumerable<CategoryResponse>> GetAllAsync(bool IncludeNotActive, CancellationToken cancellationToken = default)
    {
        var query = _categoryRepo.QueryAll(IncludeNotActive);

        return await query.ProjectToType<CategoryResponse>().ToListAsync(cancellationToken);

    }

    public async Task<Result> UpdateAsync(int CategoryId, CategoryRequest request, CancellationToken cancellationToken = default)
    {
        var Category = await _categoryRepo.GetByIdAsync(CategoryId, cancellationToken);
        if (Category is null) return Result.Failure(CategoryErrors.NotFound);

        var isExist = await _categoryRepo.ExistsByNameAsync(request.Name);
        if (isExist) return Result.Failure(CategoryErrors.DuplicatedCategory);

        Category.Name = request.Name;
        Category.Description = request.Description;
        await _categoryRepo.UpdateAsync(Category, cancellationToken);

        return Result.Success();
    }

    public async Task<Result> ToggleStatusAsync(int CategoryId, CancellationToken cancellationToken = default)
    {
        var Category = await _categoryRepo.GetByIdAsync(CategoryId, cancellationToken);
        if (Category is null) return Result.Failure(CategoryErrors.NotFound);

        Category.IsActive = !Category.IsActive;
        await _categoryRepo.UpdateAsync(Category, cancellationToken);
        return Result.Success();
    }
}
