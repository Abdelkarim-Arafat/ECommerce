namespace ECommerce.Contracts.Files;

public record UploadImageRequest(
    IFormFile Image
);