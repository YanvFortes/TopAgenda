using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Whatsapp.Message;

public class SendTemplateRequestDTO
{
    [JsonPropertyName("messaging_product")]
    public string MessagingProduct { get; set; } = "whatsapp";

    [JsonPropertyName("recipient_type")]
    public string RecipientType { get; set; } = "individual";

    [JsonPropertyName("to")]
    public string To { get; set; } = null!;

    [JsonPropertyName("type")]
    public string Type { get; set; } = "template";

    [JsonPropertyName("template")]
    public TemplateSendDTO Template { get; set; } = null!;
}