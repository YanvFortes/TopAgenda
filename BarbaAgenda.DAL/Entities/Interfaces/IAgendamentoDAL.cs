using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using System.Linq.Expressions;

namespace BarbaAgenda.DAL.Entities.Interfaces;

public interface IAgendamentoDAL
{
    IQueryable<Agendamento> GetQuery(bool asNoTracking = true, params Expression<Func<Agendamento, object>>[] includes);
    Task<AgendamentoDTO?> GetByIdAsync(int id);
    Task<AgendamentoDTO> CreateAsync(AgendamentoDTO dto);
    Task<AgendamentoDTO?> EditAsync(int id, AgendamentoDTO dto);
    Task<bool> DeleteAsync(int id);
}
