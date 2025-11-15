namespace ECommerce.Entities;

public class StripeSettings
{
    public string SecretKey { get; set; } = string.Empty;
    public string PublishableKey { get; set; } = string.Empty;
    public string SuccessRoute { get; set; } = string.Empty;
    public string CancelRoute { get; set; } = string.Empty;
    public string WebhookSecret { get; set; } = string.Empty;
}
