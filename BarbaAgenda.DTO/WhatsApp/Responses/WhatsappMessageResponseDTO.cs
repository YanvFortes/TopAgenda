namespace BarbaAgenda.DTO.WhatsApp.Responses;

public class WhatsappMessageResponseDTO
{
    public List<ContactDTO>? Contacts { get; set; }
    public List<MessageDTO>? Messages { get; set; }
}
