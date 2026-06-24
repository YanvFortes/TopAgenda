using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Email;

public class BrevoSenderDTO
{
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}
