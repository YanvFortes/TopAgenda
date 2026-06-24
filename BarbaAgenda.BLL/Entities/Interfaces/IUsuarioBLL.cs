using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Requests;
using BarbaAgenda.DTO.Utils;

namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IUsuarioBLL
{
    Task<PagedResultDTO<UsuarioDTO>> ObterPaginadoAsync(int page, int size, string? search);
    Task<UsuarioDTO?> ObterPorIdAsync(int id);
    Task<RetornoDTO<bool>> CriarAsync(UsuarioCriarRequestDTO dto);
    Task<RetornoDTO<bool>> AtualizarAsync(UsuarioEditarRequestDTO dto);
    Task<RetornoDTO<bool>> ExcluirAsync(int id);
}
