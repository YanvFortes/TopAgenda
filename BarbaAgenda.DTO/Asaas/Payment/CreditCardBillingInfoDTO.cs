using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Asaas.Payment;

public class CreditCardBillingInfoDTO
{
    [JsonPropertyName("creditCardNumber")]
    public string? CreditCardNumber { get; set; }

    [JsonPropertyName("creditCardBrand")]
    public string? CreditCardBrand { get; set; }

    [JsonPropertyName("creditCardToken")]
    public string? CreditCardToken { get; set; }
}