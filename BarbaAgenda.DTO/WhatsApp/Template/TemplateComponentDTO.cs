using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.WhatsApp.Template;

public class TemplateComponentDTO
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = null!;

    [JsonPropertyName("format")]
    public string? Format { get; set; }

    [JsonPropertyName("text")]
    public string? Text { get; set; }

    [JsonPropertyName("example")]
    public object? Example { get; set; }

    [JsonPropertyName("buttons")]
    public List<TemplateButtonDTO>? Buttons { get; set; }
}
