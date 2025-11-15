namespace ECommerce.Controllers;
[Route("[controller]")]
[ApiController]
public class CategoryController(ICategoryService categoryService) : ControllerBase
{
    private readonly ICategoryService _categoryService = categoryService;

    [HttpGet("{id:int}")]
    [HasPermission(Permissions.GetCategory)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _categoryService.GetByIdAsync(id, cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("")]
    public async Task<IActionResult> GetAll([FromQuery] bool IncludeNotActive, CancellationToken cancellationToken) =>
        Ok(await _categoryService.GetAllAsync(IncludeNotActive, cancellationToken));

    [HttpPut("{id:int}/update")]
    public async Task<IActionResult> Update(int id, CategoryRequest request, CancellationToken cancellationToken)
    {
        var result = await _categoryService.UpdateAsync(id, request, cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPost("")]
    [HasPermission(Permissions.AddCategory)]
    public async Task<IActionResult> Add(CategoryRequest request, CancellationToken cancellationToken)
    {
        var result = await _categoryService.AddAsync(request, cancellationToken);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value.Adapt<CategoryResponse>())
            : result.ToProblem();
    }

    [HttpPut("{id:int}/toggle-status")]
    [HasPermission(Permissions.updateCategory)]
    public async Task<IActionResult> ToggleStatus(int id, CancellationToken cancellationToken)
    {
        var result = await _categoryService.ToggleStatusAsync(id, cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblem();
    }

}
