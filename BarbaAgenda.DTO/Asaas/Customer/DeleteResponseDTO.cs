using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Asaas.Customer;

public class DeleteResponseDTO
{
    [JsonPropertyName("deleted")]
    public bool Deleted { get; set; }

    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;
}
