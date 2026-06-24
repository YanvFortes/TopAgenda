using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Enums;
using System.Linq.Expressions;

namespace BarbaAgenda.DAL.Entities.Interfaces;

public interface IAssinaturaDAL
{
    IQueryable<Assinatura> GetQuery(bool asNoTracking = true, params Expression<Func<Assinatura, object>>[] includes);
    Task<AssinaturaDTO?> GetByIdAsync(int id);
    Task<AssinaturaDTO> CreateAsync(AssinaturaDTO dto);
    Task<AssinaturaDTO?> EditAsync(int id, AssinaturaDTO dto);
    Task<bool> DeleteAsync(int id);

    Task<AssinaturaDTO?> ObterPorEmpresaAsync(int empresaId);
    Task<AssinaturaDTO?> ObterPorSubscriptionIdAsync(string subscriptionId);
    Task<bool> EmpresaPossuiAssinaturaAsync(int empresaId);
    Task<bool> AtualizarStatusAsync(int empresaId, StatusAssinatura status);
    Task<bool> AtualizarProximaCobrancaAsync(int empresaId, DateTime data);
}
