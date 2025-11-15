namespace ECommerce.Contracts.Rating;

public class RatingRequestValidator: AbstractValidator<RatingRequest>
{
    public RatingRequestValidator()
    {
        RuleFor(x => x.Stars).GreaterThan(0).LessThan(6);
        RuleFor(x => x.Comment).MaximumLength(100);
    }
}
