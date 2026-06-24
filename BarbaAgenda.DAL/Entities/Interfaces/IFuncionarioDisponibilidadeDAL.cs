using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using System.Linq.Expressions;

namespace BarbaAgenda.DAL.Entities.Interfaces;

public interface IFuncionarioDisponibilidadeDAL
{
    IQueryable<FuncionarioDisponibilidade> GetQuery(bool asNoTracking = true, params Expression<Func<FuncionarioDisponibilidade, object>>[] includes);
    Task<FuncionarioDisponibilidadeDTO?> GetByIdAsync(int id);
    Task<FuncionarioDisponibilidadeDTO> CreateAsync(FuncionarioDisponibilidadeDTO dto);
    Task<FuncionarioDisponibilidadeDTO?> EditAsync(int id, FuncionarioDisponibilidadeDTO dto);
    Task<bool> DeleteAsync(int id);
}