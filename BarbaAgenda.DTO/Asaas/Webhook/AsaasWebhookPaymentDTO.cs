using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Asaas.Webhook;

public class AsaasWebhookPaymentDTO
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("subscription")]
    public string? Subscription { get; set; }

    [JsonPropertyName("value")]
    public decimal? Value { get; set; }
}
