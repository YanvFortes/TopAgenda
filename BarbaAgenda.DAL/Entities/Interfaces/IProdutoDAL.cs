using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using System.Linq.Expressions;

namespace BarbaAgenda.DAL.Entities.Interfaces;

public interface IProdutoDAL
{
    IQueryable<Produto> GetQuery(bool asNoTracking = true, params Expression<Func<Produto, object>>[] includes);
    Task<ProdutoDTO?> GetByIdAsync(int id);
    Task<ProdutoDTO> CreateAsync(ProdutoDTO dto);
    Task<ProdutoDTO?> EditAsync(int id, ProdutoDTO dto);
    Task<bool> DeleteAsync(int id);
}