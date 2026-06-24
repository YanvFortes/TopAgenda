using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Asaas.Payment;

public class BankSlipBillingInfoDTO
{
    [JsonPropertyName("identificationField")]
    public string? IdentificationField { get; set; }

    [JsonPropertyName("nossoNumero")]
    public string? NossoNumero { get; set; }

    [JsonPropertyName("barCode")]
    public string? BarCode { get; set; }

    [JsonPropertyName("bankSlipUrl")]
    public string? BankSlipUrl { get; set; }
}