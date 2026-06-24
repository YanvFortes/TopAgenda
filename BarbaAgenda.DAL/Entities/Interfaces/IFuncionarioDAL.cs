using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using System.Linq.Expressions;

namespace BarbaAgenda.DAL.Entities.Interfaces;

public interface IFuncionarioDAL
{
    IQueryable<Funcionario> GetQuery(bool asNoTracking = true, params Expression<Func<Funcionario, object>>[] includes);
    Task<FuncionarioDTO?> GetByIdAsync(int id);
    Task<FuncionarioDTO> CreateAsync(FuncionarioDTO dto);
    Task<FuncionarioDTO?> EditAsync(int id, FuncionarioDTO dto);
    Task<bool> DeleteAsync(int id);
}