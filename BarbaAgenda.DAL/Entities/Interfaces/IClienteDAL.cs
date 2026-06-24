using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using System.Linq.Expressions;

namespace BarbaAgenda.DAL.Entities.Interfaces;

public interface IClienteDAL
{
    IQueryable<Cliente> GetQuery(bool asNoTracking = true, params Expression<Func<Cliente, object>>[] includes);
    Task<ClienteDTO?> GetByIdAsync(int id);
    Task<ClienteDTO> CreateAsync(ClienteDTO dto);
    Task<ClienteDTO?> EditAsync(int id, ClienteDTO dto);
    Task<bool> DeleteAsync(int id);
}