using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Email;

public class BrevoEmailRequestDTO
{
    [JsonPropertyName("sender")]
    public BrevoSenderDTO Sender { get; set; } = null!;

    [JsonPropertyName("to")]
    public List<BrevoToDTO> To { get; set; } = [];

    [JsonPropertyName("subject")]
    public string Subject { get; set; } = string.Empty;

    [JsonPropertyName("htmlContent")]
    public string HtmlContent { get; set; } = string.Empty;
}
