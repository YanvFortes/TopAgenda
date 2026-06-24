using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using System.Linq.Expressions;

namespace BarbaAgenda.DAL.Entities.Interfaces;

public interface IWebhookDAL
{
    IQueryable<Webhook> GetQuery(bool asNoTracking = true, params Expression<Func<Webhook, object>>[] includes);
    Task<WebhookDTO> CreateAsync(WebhookDTO dto);
    Task<WebhookDTO?> EditAsync(int id, WebhookDTO dto);
}
