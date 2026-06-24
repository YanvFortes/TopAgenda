using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using System.Linq.Expressions;

namespace BarbaAgenda.DAL.Entities.Interfaces;

public interface IFidelidadeClienteDAL
{
    IQueryable<FidelidadeCliente> GetQuery(bool asNoTracking = true, params Expression<Func<FidelidadeCliente, object>>[] includes);
    Task<FidelidadeClienteDTO?> GetByIdAsync(int id);
    Task<FidelidadeClienteDTO> CreateAsync(FidelidadeClienteDTO dto);
    Task<FidelidadeClienteDTO?> EditAsync(int id, FidelidadeClienteDTO dto);
    Task<bool> DeleteAsync(int id);
}