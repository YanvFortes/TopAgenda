using BarbaAgenda.DTO.Asaas.Webhook;
using BarbaAgenda.DTO.Utils;

namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IWebhookBLL
{
    Task<RetornoDTO<bool>> ProcessarWebhookAsaasAsync(AsaasWebhookDTO request);
}