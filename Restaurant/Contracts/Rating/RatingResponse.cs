namespace ECommerce.Contracts.Rating;

public record RatingResponse(
    int RatingCount,
    int[] Stars,
    double AverageRating
);
