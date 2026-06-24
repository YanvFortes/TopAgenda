using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using System.Linq.Expressions;

namespace BarbaAgenda.DAL.Entities.Interfaces;

public interface IServicoDAL
{
    IQueryable<Servico> GetQuery(bool asNoTracking = true, params Expression<Func<Servico, object>>[] includes);
    Task<ServicoDTO?> GetByIdAsync(int id);
    Task<ServicoDTO> CreateAsync(ServicoDTO dto);
    Task<ServicoDTO?> EditAsync(int id, ServicoDTO dto);
    Task<bool> DeleteAsync(int id);
}