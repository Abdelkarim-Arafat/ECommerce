namespace ECommerce.Services.Interfaces;

public interface IProductService
{
    Task<bool> CheckOnAmountInStock(int productId, int amount);
    Task<Result<ProductResponse>> AddAsync(ProductRequest request, CancellationToken cancellationToken);
    Task<PaginatedList<ProductResponse>> GetAllAsync(
        FiltersRequest request,
        bool IncludeNotAvailable,
        CancellationToken cancellationToken);
    Task<Result> UpdateAsync(int productId, UpdateProductRequest request, CancellationToken cancellationToken);
    Task<PaginatedList<ProductResponse>> GetProductsCategory(
        int categoryId,
        FiltersRequest request,
        bool IncludeNotAvailable,
        CancellationToken cancellationToken);
    Task<Result<ProductResponse>> GetByIdAsync(int productId, CancellationToken cancellationToken);
    Task<Result<string>> UploadImageAsync(int productId, IFormFile img, CancellationToken cancellationToken);
    Task<Result> DeleteImageAsync(int productId, CancellationToken cancellationToken);

}