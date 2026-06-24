using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Asaas.Subscription;

public class SubscriptionCreateRequestDTO
{
    [JsonPropertyName("customer")]
    public string Customer { get; set; } = null!;

    [JsonPropertyName("billingType")]
    public string BillingType { get; set; } = null!;

    [JsonPropertyName("value")]
    public decimal Value { get; set; }

    [JsonPropertyName("nextDueDate")]
    public DateTime NextDueDate { get; set; }

    [JsonPropertyName("cycle")]
    public string Cycle { get; set; } = "MONTHLY";

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("endDate")]
    public DateTime? EndDate { get; set; }

    [JsonPropertyName("maxPayments")]
    public int? MaxPayments { get; set; }

    [JsonPropertyName("externalReference")]
    public string? ExternalReference { get; set; }
}
