using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Asaas.CreditCard;

public class CreditCardHolderInfoDTO
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;

    [JsonPropertyName("email")]
    public string Email { get; set; } = null!;

    [JsonPropertyName("cpfCnpj")]
    public string CpfCnpj { get; set; } = null!;

    [JsonPropertyName("postalCode")]
    public string PostalCode { get; set; } = null!;

    [JsonPropertyName("addressNumber")]
    public string AddressNumber { get; set; } = null!;

    [JsonPropertyName("phone")]
    public string Phone { get; set; } = null!;
}
