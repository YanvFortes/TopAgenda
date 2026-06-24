using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Whatsapp.Message;

public class TemplateSendDTO
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;

    [JsonPropertyName("language")]
    public LanguageDTO Language { get; set; } = new();

    [JsonPropertyName("components")]
    public List<ComponentSendDTO>? Components { get; set; }
}