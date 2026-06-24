using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;

namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IClienteBLL
{
    Task<PagedResultDTO<ClienteDTO>> ObterPaginadoAsync(
        int page,
        int size,
        string? search);

    Task<ClienteDTO?> ObterPorIdAsync(int id);
    Task<RetornoDTO<bool>> CriarAsync(ClienteDTO dto);
    Task<RetornoDTO<bool>> EditarAsync(int id, ClienteDTO dto);
    Task<RetornoDTO<bool>> ExcluirAsync(int id);
}