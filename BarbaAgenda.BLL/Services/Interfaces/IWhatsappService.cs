using BarbaAgenda.DTO.Whatsapp.Message;

namespace BarbaAgenda.BLL.Services.Interfaces;

public interface IWhatsappService
{
    Task EnviarTemplateAsync(SendTemplateRequestDTO request);
}