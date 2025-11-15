namespace ECommerce.Contracts.Rating;

public record RatingRequest(
    int Stars,
    string Comment
);
