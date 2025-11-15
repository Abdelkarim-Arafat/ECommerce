namespace ECommerce.Contracts.Rating;

public record ProductRatingsResponse(
    int OneStar,
    int TwoStar,
    int ThreeStar,
    int FourStar,
    int FiveStar
);
