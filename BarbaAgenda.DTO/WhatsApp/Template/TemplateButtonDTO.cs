using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.WhatsApp.Template;

public class TemplateButtonDTO
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = null!;

    [JsonPropertyName("text")]
    public string Text { get; set; } = null!;

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("phone_number")]
    public string? PhoneNumber { get; set; }
}