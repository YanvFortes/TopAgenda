using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Asaas.Payment;

public class PixBillingInfoDTO
{
    [JsonPropertyName("encodedImage")]
    public string? EncodedImage { get; set; }

    [JsonPropertyName("payload")]
    public string? Payload { get; set; }

    [JsonPropertyName("expirationDate")]
    public DateTime? ExpirationDate { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}