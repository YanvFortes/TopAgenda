using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Asaas.Payment;

public class PaymentBillingInfoDTO
{
    [JsonPropertyName("pix")]
    public PixBillingInfoDTO? Pix { get; set; }

    [JsonPropertyName("creditCard")]
    public CreditCardBillingInfoDTO? CreditCard { get; set; }

    [JsonPropertyName("bankSlip")]
    public BankSlipBillingInfoDTO? BankSlip { get; set; }
}