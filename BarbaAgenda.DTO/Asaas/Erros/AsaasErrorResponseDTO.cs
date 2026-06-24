using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Asaas.Erros;

public class AsaasErrorResponseDTO
{
    [JsonPropertyName("errors")]
    public List<AsaasErrorDTO>? Errors { get; set; }
}
