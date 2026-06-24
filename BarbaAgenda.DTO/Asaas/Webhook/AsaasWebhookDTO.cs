using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Asaas.Webhook;

public class AsaasWebhookDTO
{
    [JsonPropertyName("event")]
    public string Event { get; set; } = string.Empty;

    [JsonPropertyName("payment")]
    public AsaasWebhookPaymentDTO? Payment { get; set; }
}
