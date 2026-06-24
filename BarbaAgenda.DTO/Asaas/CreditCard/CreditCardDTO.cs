using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Asaas.CreditCard;

public class CreditCardDTO
{
    [JsonPropertyName("holderName")]
    public string HolderName { get; set; } = null!;

    [JsonPropertyName("number")]
    public string Number { get; set; } = null!;

    [JsonPropertyName("expiryMonth")]
    public string ExpiryMonth { get; set; } = null!;

    [JsonPropertyName("expiryYear")]
    public string ExpiryYear { get; set; } = null!;

    [JsonPropertyName("ccv")]
    public string Ccv { get; set; } = null!;
}
