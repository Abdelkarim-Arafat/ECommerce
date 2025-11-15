namespace ECommerce.Errors;

public class CategoryErrors
{
    public static readonly Error NotFound =
        new("PollError", "Not Found", StatusCodes.Status400BadRequest);

    public static readonly Error DuplicatedCategory =
        new("Category.Duplicated", "another Category with the same Name is exist", StatusCodes.Status409Conflict);
}

