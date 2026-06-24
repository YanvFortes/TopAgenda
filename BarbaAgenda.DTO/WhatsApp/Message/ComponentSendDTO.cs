using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Whatsapp.Message;

public class ComponentSendDTO
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "body";

    [JsonPropertyName("parameters")]
    public List<ParameterDTO> Parameters { get; set; } = new();
}