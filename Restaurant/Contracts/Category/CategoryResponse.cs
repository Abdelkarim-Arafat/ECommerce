namespace ECommerce.Contracts.Category;

public record CategoryResponse(
    int Id,
    string Name,
    string Description,
    bool IsActive
);