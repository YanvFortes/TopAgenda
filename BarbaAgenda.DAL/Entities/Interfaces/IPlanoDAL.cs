using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using System.Linq.Expressions;

namespace BarbaAgenda.DAL.Entities.Interfaces;

public interface IPlanoDAL
{
    IQueryable<Plano> GetQuery(bool asNoTracking = true, params Expression<Func<Plano, object>>[] includes);
    Task<PlanoDTO?> GetByIdAsync(int id);
    Task<PlanoDTO> CreateAsync(PlanoDTO dto);
    Task<PlanoDTO?> EditAsync(int id, PlanoDTO dto);
    Task<bool> DeleteAsync(int id);

    Task<List<Plano>> ListarAtivosAsync();
    Task<Plano?> ObterPlanoPadraoAsync();

}
