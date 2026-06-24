using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using System.Linq.Expressions;

namespace BarbaAgenda.DAL.Entities.Interfaces;

public interface IRegraFidelidadeDAL
{
    IQueryable<RegraFidelidade> GetQuery(bool asNoTracking = true, params Expression<Func<RegraFidelidade, object>>[] includes);
    Task<RegraFidelidadeDTO?> GetByIdAsync(int id);
    Task<RegraFidelidadeDTO> CreateAsync(RegraFidelidadeDTO dto);
    Task<RegraFidelidadeDTO?> EditAsync(int id, RegraFidelidadeDTO dto);
    Task<bool> DeleteAsync(int id);
}