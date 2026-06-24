using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;

namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IFuncionarioBLL
{
    Task<PagedResultDTO<FuncionarioDTO>> ObterPaginadoAsync(
        int page,
        int size,
        string? search);

    Task<List<FuncionarioDTO>> ObterAtivosAsync();

    Task<FuncionarioDTO?> ObterPorIdAsync(int id);

    Task<RetornoDTO<bool>> CriarAsync(FuncionarioDTO dto);

    Task<RetornoDTO<bool>> EditarAsync(int id, FuncionarioDTO dto);

    Task<RetornoDTO<bool>> ExcluirAsync(int id);

    Task<RetornoDTO<bool>> AtivarAsync(int id);

    Task<RetornoDTO<bool>> DesativarAsync(int id);
}