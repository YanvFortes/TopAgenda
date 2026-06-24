using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using System.Linq.Expressions;

namespace BarbaAgenda.DAL.Entities.Interfaces;

public interface IFuncionarioBloqueioDAL
{
    IQueryable<FuncionarioBloqueio> GetQuery(bool asNoTracking = true, params Expression<Func<FuncionarioBloqueio, object>>[] includes);

    Task<FuncionarioBloqueioDTO?> GetByIdAsync(int id);

    Task<FuncionarioBloqueioDTO> CreateAsync(FuncionarioBloqueioDTO dto);

    Task<FuncionarioBloqueioDTO?> EditAsync(int id, FuncionarioBloqueioDTO dto);

    Task<bool> DeleteAsync(int id);
}