using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using System.Linq.Expressions;

namespace BarbaAgenda.DAL.Entities.Interfaces;

public interface IMovimentacaoEstoqueDAL
{
    IQueryable<MovimentacaoEstoque> GetQuery(bool asNoTracking = true, params Expression<Func<MovimentacaoEstoque, object>>[] includes);
    Task<MovimentacaoEstoqueDTO?> GetByIdAsync(int id);
    Task<MovimentacaoEstoqueDTO> CreateAsync(MovimentacaoEstoqueDTO dto);
    Task<MovimentacaoEstoqueDTO?> EditAsync(int id, MovimentacaoEstoqueDTO dto);
    Task<bool> DeleteAsync(int id);
}