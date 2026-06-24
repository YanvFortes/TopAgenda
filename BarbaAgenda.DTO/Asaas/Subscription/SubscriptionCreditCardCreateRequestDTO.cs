using BarbaAgenda.DTO.Asaas.CreditCard;
using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Asaas.Subscription;

public class SubscriptionCreditCardCreateRequestDTO : SubscriptionCreateRequestDTO
{
    [JsonPropertyName("creditCard")]
    public CreditCardDTO CreditCard { get; set; } = null!;

    [JsonPropertyName("creditCardHolderInfo")]
    public CreditCardHolderInfoDTO CreditCardHolderInfo { get; set; } = null!;

    [JsonPropertyName("remoteIp")]
    public string RemoteIp { get; set; } = null!;
}
