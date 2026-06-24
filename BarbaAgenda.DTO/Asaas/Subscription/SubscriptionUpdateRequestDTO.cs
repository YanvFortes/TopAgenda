using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Asaas.Subscription;

public class SubscriptionUpdateRequestDTO
{
    [JsonPropertyName("billingType")]
    public string? BillingType { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("nextDueDate")]
    public DateTime? NextDueDate { get; set; }

    [JsonPropertyName("cycle")]
    public string? Cycle { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("endDate")]
    public DateTime? EndDate { get; set; }

    [JsonPropertyName("updatePendingPayments")]
    public bool? UpdatePendingPayments { get; set; }

    [JsonPropertyName("externalReference")]
    public string? ExternalReference { get; set; }
}
