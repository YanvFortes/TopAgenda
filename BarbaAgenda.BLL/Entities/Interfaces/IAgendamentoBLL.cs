using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Public;
using BarbaAgenda.DTO.Utils;

namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IAgendamentoBLL
{
    Task<PagedResultDTO<AgendamentoDTO>> ObterPaginadoAsync(
        int page,
        int size,
        string? search);

    Task<List<AgendamentoDTO>> ObterAgendaPeriodoAsync(
        DateTime dataInicio,
        DateTime dataFim,
        int? funcionarioId,
        int? servicoId);

    Task<List<DateTime>> ObterHorariosDisponiveisPublicoAsync(
     string slugEmpresa,
     int funcionarioId,
     int servicoId,
     DateTime data);

    Task<AgendamentoDTO?> ObterPorIdAsync(int id);

    Task<EmpresaPublicoDTO?> ObterDadosPublicosAsync(string slug);

    Task<RetornoDTO<bool>> CriarAsync(AgendamentoDTO dto);

    Task<RetornoDTO<bool>> CriarPublicoAsync(AgendamentoPublicoDTO dto);

    Task<RetornoDTO<bool>> EditarAsync(int id, AgendamentoDTO dto);

    Task<RetornoDTO<bool>> ExcluirAsync(int id);

    Task<RetornoDTO<bool>> ConfirmarAsync(int id);

    Task<RetornoDTO<bool>> CancelarAsync(int id);

    Task<RetornoDTO<bool>> FinalizarAsync(int id);

    Task<RetornoDTO<bool>> MarcarNaoCompareceuAsync(int id);

    Task<RetornoDTO<bool>> ReagendarAsync(
        int id,
        DateTime novoInicio,
        DateTime novoFim);
}
