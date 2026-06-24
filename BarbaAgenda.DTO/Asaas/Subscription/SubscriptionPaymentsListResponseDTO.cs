using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Asaas.Subscription;

public class SubscriptionPaymentsListResponseDTO
{
    [JsonPropertyName("object")]
    public string Object { get; set; } = null!;

    [JsonPropertyName("hasMore")]
    public bool HasMore { get; set; }

    [JsonPropertyName("totalCount")]
    public int TotalCount { get; set; }

    [JsonPropertyName("limit")]
    public int Limit { get; set; }

    [JsonPropertyName("offset")]
    public int Offset { get; set; }

    [JsonPropertyName("data")]
    public List<SubscriptionPaymentDTO> Data { get; set; } = [];
}
