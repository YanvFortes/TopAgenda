using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Asaas.Erros;

public class AsaasErrorDTO
{
    [JsonPropertyName("code")]
    public string Code { get; set; } = "";

    [JsonPropertyName("description")]
    public string Description { get; set; } = "";
}
