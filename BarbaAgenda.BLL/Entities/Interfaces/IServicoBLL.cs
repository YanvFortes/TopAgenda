using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;

namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IServicoBLL
{
    Task<PagedResultDTO<ServicoDTO>> ObterPaginadoAsync(
        int page,
        int size,
        string? search);

    Task<ServicoDTO?> ObterPorIdAsync(int id);

    Task<RetornoDTO<bool>> CriarAsync(ServicoDTO dto);

    Task<RetornoDTO<bool>> EditarAsync(int id, ServicoDTO dto);

    Task<RetornoDTO<bool>> ExcluirAsync(int id);
}