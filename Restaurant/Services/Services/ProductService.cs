using ECommerce.Entities;
using Microsoft.Extensions.Caching.Hybrid;
using System.Linq.Dynamic.Core;
using System.Reflection.Metadata.Ecma335;


namespace ECommerce.Services.Services;
public class ProductService(IProductRepo productRepo,
    IWebHostEnvironment webHostEnvironment,
    IRatingRepo ratingRepo,
    IRatingService ratingService,
    HybridCache hybridCache
    ) : IProductService
{
    private readonly string imagePath = $"{webHostEnvironment.WebRootPath}/Images/Products";
    private readonly IProductRepo _productRepo = productRepo;
    private readonly IRatingRepo _ratingRepo = ratingRepo;
    private readonly IRatingService _ratingService = ratingService;
    private readonly HybridCache _hybridCache = hybridCache;
    private readonly string ProductCacheVersionKey = "products:version";

    private async Task<string> GetCacheVersionKey(CancellationToken cancellationToken)
    {
        return await _hybridCache.GetOrCreateAsync(
            ProductCacheVersionKey,
            entry => new ValueTask<string>("v1"),
            cancellationToken: cancellationToken
            );
    }

    private async Task InvalidateAllProductCacheAsync(CancellationToken cancellationToken)
    {
        var result = await GetCacheVersionKey(cancellationToken);

        await _hybridCache.SetAsync(ProductCacheVersionKey ,
            $"v{int.Parse(result[1..]) + 1}" , cancellationToken: cancellationToken);
    }

    public async Task<bool> CheckOnAmountInStock(int productId, int amount)
    {
        var product = await _productRepo.GetByIdAsync(productId);
        if (product == null) return false;

        return amount >= product.UnitsInStock;
    }
    public async Task<Result<ProductResponse>> AddAsync(
        ProductRequest request,
        CancellationToken cancellationToken = default)
    {
        var isExist = await _productRepo.ExistsByNameAsync(request.Name, request.CategoryId, cancellationToken);
        if (isExist) return Result.Failure<ProductResponse>(ProductErrors.DuplicatedProduct);

        var newProduct = request.Adapt<Product>();
        await _productRepo.AddAsync(newProduct, cancellationToken);

        await InvalidateAllProductCacheAsync(cancellationToken);

        return Result.Success(newProduct.Adapt<ProductResponse>());
    }

    public async Task<Result<string>> UploadImageAsync(
        int productId,
        IFormFile img,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepo.GetByIdAsync(productId, cancellationToken);
        if (product is null) return Result.Failure<string>(ProductErrors.NotFound);

        if (!string.IsNullOrEmpty(product.ImageUrl))
        {
            var oldPath = Path.Combine(webHostEnvironment.WebRootPath, product.ImageUrl);
            if (File.Exists(oldPath)) File.Delete(oldPath);
        }

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(img.FileName)}";
        string path = Path.Combine(imagePath, fileName);
        using FileStream stream = File.Create(path);
        await img.CopyToAsync(stream, cancellationToken);

        product.ImageUrl = $"Images/Products/{fileName}";
        await _productRepo.UpdateAsync(product, cancellationToken);

        await InvalidateAllProductCacheAsync(cancellationToken);
        return Result.Success(product.ImageUrl);
    }

    public async Task<Result> DeleteImageAsync(
        int productId,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepo.GetByIdAsync(productId, cancellationToken);
        if (product is null) return Result.Failure<string>(ProductErrors.NotFound);

        if (!string.IsNullOrEmpty(product.ImageUrl))
        {
            var path = Path.Combine(webHostEnvironment.WebRootPath, product.ImageUrl);
            if (File.Exists(path)) File.Delete(path);

            product.ImageUrl = null;
            await _productRepo.UpdateAsync(product, cancellationToken);
        }
        await InvalidateAllProductCacheAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<ProductResponse>> GetByIdAsync(
        int productId,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepo.GetByIdAsync(productId, cancellationToken);
        if (product is null) return Result.Failure<ProductResponse>(ProductErrors.NotFound);

        return Result.Success(product.Adapt<ProductResponse>());
    }

    public async Task<PaginatedList<ProductResponse>> GetProductsCategory(
        int categoryId,
        FiltersRequest request,
        bool IncludeNotAvailable,
        CancellationToken cancellationToken = default)
    {
        string version = await GetCacheVersionKey(cancellationToken);
        string cacheKey = $"products:{version}:{categoryId}:{IncludeNotAvailable}{request.SearchValue}:{request.SortColumn}:{request.SortDirection}:{request.PageNumber}:{request.PageSize}";

        var response = await _hybridCache.GetOrCreateAsync(
            cacheKey,
            async cacheEntry =>
            {
                var query = _productRepo.QueryByCategory(categoryId, IncludeNotAvailable);

                if (!string.IsNullOrEmpty(request.SearchValue))
                    query = query.Where(x => x.Name.Contains(request.SearchValue));

                if (!string.IsNullOrEmpty(request.SortColumn))
                    query = query.OrderBy($"{request.SortColumn} {request.SortDirection}");

                var source = query.ProjectToType<ProductResponse>();

                var result = await PaginatedList<ProductResponse>
                    .CreateAsync(source, request.PageNumber, request.PageSize, cancellationToken);
               
                foreach(var item in result.Items)
                {
                    item.RatingResponse = (await _ratingService.GetRatingDetailsAsync(item.Id, cancellationToken)).Value;
                }

                return result;
            });

        return response;
    }

    public async Task<Result> UpdateAsync(
        int productId,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepo.GetByIdAsync(productId, cancellationToken);
        if (product is null) return Result.Failure(ProductErrors.NotFound);

        var isExist = await _productRepo.ExistsByNameExceptIdAsync(request.Name, productId, cancellationToken);
        if (isExist) return Result.Failure(ProductErrors.DuplicatedProduct);

        request.Adapt(product);
        await _productRepo.UpdateAsync(product, cancellationToken);

        await InvalidateAllProductCacheAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<PaginatedList<ProductResponse>> GetAllAsync(
        FiltersRequest request,
        bool IncludeNotAvailable,
        CancellationToken cancellationToken = default)
    {

        string version = await GetCacheVersionKey(cancellationToken);
        string cacheKey = $"products:{version}:{IncludeNotAvailable}{request.SearchValue}:{request.SortColumn}:{request.SortDirection}:{request.PageNumber}:{request.PageSize}";


        var response = await _hybridCache.GetOrCreateAsync(
            cacheKey,
            async cacheEntry =>
            {
                var query = _productRepo.QueryAll(IncludeNotAvailable);

                if (!string.IsNullOrEmpty(request.SearchValue))
                    query = query.Where(x => x.Name.Contains(request.SearchValue));

                if (!string.IsNullOrEmpty(request.SortColumn))
                    query = query.OrderBy($"{request.SortColumn} {request.SortDirection}");

                var source = query.ProjectToType<ProductResponse>();
                var result = await PaginatedList<ProductResponse>
                    .CreateAsync(source, request.PageNumber, request.PageSize, cancellationToken);

                foreach (var item in result.Items)
                {
                    item.RatingResponse = (await _ratingService.GetRatingDetailsAsync(item.Id, cancellationToken)).Value;
                }

                return result;

            });
        return response;
    }
}
