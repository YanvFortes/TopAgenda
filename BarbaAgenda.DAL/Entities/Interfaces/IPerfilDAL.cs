using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using System.Linq.Expressions;
namespace BarbaAgenda.DAL.Entities.Interfaces;

public interface IPerfilDAL
{
    IQueryable<Perfil> GetQuery(bool asNoTracking = true, params Expression<Func<Perfil, object>>[] includes);
    Task<PerfilDTO?> GetByIdAsync(int id);
    Task<PerfilDTO> CreateAsync(PerfilDTO dto);
    Task<PerfilDTO?> EditAsync(int id, PerfilDTO dto);
    Task<bool> DeleteAsync(int id);
}
