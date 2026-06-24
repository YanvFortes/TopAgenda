using System.Text.Json.Serialization;

namespace BarbaAgenda.DTO.Email;

public class BrevoToDTO
{
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string? Name { get; set; }
}
