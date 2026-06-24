using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Whatsapp.Message;

public class LanguageDTO
{
    [JsonPropertyName("code")]
    public string Code { get; set; } = "pt_BR";
}