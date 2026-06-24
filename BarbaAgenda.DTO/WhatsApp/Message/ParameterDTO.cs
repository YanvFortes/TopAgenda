using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Whatsapp.Message;

public class ParameterDTO
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "text";

    [JsonPropertyName("parameter_name")]
    public string ParameterName { get; set; } = null!;

    [JsonPropertyName("text")]
    public string Text { get; set; } = null!;
}