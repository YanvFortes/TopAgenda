using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using System.Linq.Expressions;

namespace BarbaAgenda.DAL.Entities.Interfaces;

public interface IPagamentoDAL
{
    IQueryable<Pagamento> GetQuery(bool asNoTracking = true, params Expression<Func<Pagamento, object>>[] includes);
    Task<PagamentoDTO?> GetByIdAsync(int id);
    Task<PagamentoDTO> CreateAsync(PagamentoDTO dto);
    Task<PagamentoDTO?> EditAsync(int id, PagamentoDTO dto);
    Task<bool> DeleteAsync(int id);

    Task<List<Pagamento>> ListarPorEmpresaAsync(int empresaId);
}
