using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Asaas.Subscription;

public class SubscriptionResponseDTO
{
    [JsonPropertyName("object")]
    public string Object { get; set; } = null!;

    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    [JsonPropertyName("dateCreated")]
    public DateTime DateCreated { get; set; }

    [JsonPropertyName("customer")]
    public string Customer { get; set; } = null!;

    [JsonPropertyName("billingType")]
    public string BillingType { get; set; } = null!;

    [JsonPropertyName("cycle")]
    public string Cycle { get; set; } = null!;

    [JsonPropertyName("value")]
    public decimal Value { get; set; }

    [JsonPropertyName("nextDueDate")]
    public DateTime NextDueDate { get; set; }

    [JsonPropertyName("endDate")]
    public DateTime? EndDate { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("status")]
    public string Status { get; set; } = null!;

    [JsonPropertyName("deleted")]
    public bool Deleted { get; set; }

    [JsonPropertyName("maxPayments")]
    public int? MaxPayments { get; set; }

    [JsonPropertyName("externalReference")]
    public string? ExternalReference { get; set; }
}
