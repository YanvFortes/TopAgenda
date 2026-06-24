using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using System.Linq.Expressions;

namespace BarbaAgenda.DAL.Entities.Interfaces;

public interface IEmpresaDAL
{
    IQueryable<Empresa> GetQuery(bool asNoTracking = true, params Expression<Func<Empresa, object>>[] includes);
    Task<EmpresaDTO?> GetByIdAsync(int id);
    Task<EmpresaDTO> CreateAsync(EmpresaDTO dto);
    Task<EmpresaDTO?> EditAsync(int id, EmpresaDTO dto);
    Task<bool> DeleteAsync(int id);
}