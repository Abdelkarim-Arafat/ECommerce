using Microsoft.AspNetCore.RateLimiting;

namespace ECommerce.Controllers;
[Route("[controller]")]
[ApiController]
[EnableRateLimiting("FixedLimiter")]
public class ProductController(IProductService productService) : ControllerBase
{
    private readonly IProductService _productService = productService;

    [HttpPost("")]
    [HasPermission(Permissions.AddProduct)]
    public async Task<IActionResult> AddAsync([FromBody] ProductRequest request, CancellationToken cancellationToken)
    {
        var result = await _productService.AddAsync(request, cancellationToken);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { ProductId = result.Value.Id }, result.Value)
            : result.ToProblem();
    }

    [HttpGet("")]
    [HasPermission(Permissions.GetProduct)]
    public async Task<IActionResult> GetAllAsync([FromQuery] bool includeNotAvailable, [FromQuery] FiltersRequest request, CancellationToken cancellationToken)
    {
        var result = await _productService.GetAllAsync(request, includeNotAvailable, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{productId:int}")]
    [HasPermission(Permissions.GetProduct)]
    public async Task<IActionResult> GetById(int productId, CancellationToken cancellationToken)
    {
        var result = await _productService.GetByIdAsync(productId, cancellationToken);
        return result.IsSuccess
            ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("category/{categoryId:int}")]
    [HasPermission(Permissions.GetProduct)]
    public async Task<IActionResult> GetCategoryProductsAsync([FromQuery] FiltersRequest request, [FromQuery] bool includeNotAvailable, int categoryId, CancellationToken cancellationToken)
    {
        var result = await _productService.GetProductsCategory(categoryId, request, includeNotAvailable, cancellationToken);
        return Ok(result);
    }

    [HttpPost("{id}/upload-image")]
    [HasPermission(Permissions.updateProduct)]
    public async Task<IActionResult> UploadImage(int id, [FromForm] UploadImageRequest request, CancellationToken cancellationToken)
    {
        var result = await _productService.UploadImageAsync(id, request.Image, cancellationToken);
        return result.IsSuccess ? Ok(new { ProductImage = result.Value }) : result.ToProblem();
    }

    [HttpDelete("{id}/delete-image")]
    [HasPermission(Permissions.updateProduct)]
    public async Task<IActionResult> DeleteImage(int id, CancellationToken cancellationToken)
    {
        var result = await _productService.DeleteImageAsync(id, cancellationToken);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPut("{productId:int}")]
    [HasPermission(Permissions.updateProduct)]
    public async Task<IActionResult> Update(int productId, [FromBody] UpdateProductRequest request, CancellationToken cancellationToken)
    {
        var result = await _productService.UpdateAsync(productId, request, cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

}

