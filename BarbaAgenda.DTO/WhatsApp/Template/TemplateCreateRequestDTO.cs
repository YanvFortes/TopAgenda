using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.WhatsApp.Template;

public class TemplateCreateRequestDTO
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;

    [JsonPropertyName("language")]
    public string Language { get; set; } = "pt_BR";

    [JsonPropertyName("category")]
    public string Category { get; set; } = "utility";

    [JsonPropertyName("parameter_format")]
    public string ParameterFormat { get; set; } = "named";

    [JsonPropertyName("components")]
    public List<TemplateComponentDTO> Components { get; set; } = new();
}