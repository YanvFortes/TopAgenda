using BarbaAgenda.DTO.Dashboard;

namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IDashboardBLL
{
    Task<DashboardResumoDTO> ObterResumoAsync(DateTime inicio, DateTime fim);
    Task<List<ReceitaPorDiaDTO>> ReceitaPorDiaAsync(DateTime inicio, DateTime fim);
    Task<List<ReceitaPorFuncionarioDTO>> ReceitaPorFuncionarioAsync(DateTime inicio, DateTime fim);
    Task<List<ServicoRankingDTO>> ServicosMaisVendidosAsync(DateTime inicio, DateTime fim);
    Task<StatusAgendamentoResumoDTO> StatusResumoAsync(DateTime inicio, DateTime fim);
}
