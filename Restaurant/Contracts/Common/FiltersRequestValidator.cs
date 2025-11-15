namespace ECommerce.Contracts.Common;

public class FiltersRequestValidator : AbstractValidator<FiltersRequest>
{
    public FiltersRequestValidator()
    {
        RuleFor(x => x.SortColumn)
            .Must(ValidProductProperty)
            .When(x => !string.IsNullOrEmpty(x.SortColumn))
            .WithMessage($"Invalid SortColumn. It must match a valid property name in the {typeof(Entities.Product).Name} entity.");

        RuleFor(x => x.PageNumber)
            .GreaterThan(0)
            .WithMessage("PageNumber must be greater than 0.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("PageSize must be between 1 and 100.");

        RuleFor(x => x.SortDirection)
            .Must(dir => dir.Equals("ASC", StringComparison.OrdinalIgnoreCase)
                      || dir.Equals("DESC", StringComparison.OrdinalIgnoreCase))
            .WithMessage("SortDirection must be either 'ASC' or 'DESC'.");

        RuleFor(x => x.SearchValue)
            .MaximumLength(50)
            .When(x => !string.IsNullOrEmpty(x.SearchValue))
            .WithMessage("SearchValue cannot exceed 50 characters.");
    }

    private bool ValidProductProperty(string? sortColumn)
    {
        if (string.IsNullOrEmpty(sortColumn))
            return true;

        var productProperties = typeof(Entities.Product)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(x => x.Name.ToLower())
            .ToList();

        return productProperties.Contains(sortColumn.ToLower());
    }
}
