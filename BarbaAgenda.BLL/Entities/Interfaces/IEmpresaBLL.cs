using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;

namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IEmpresaBLL
{
    Task<PagedResultDTO<EmpresaDTO>> ObterPaginadoAsync(int page, int size, string? search);
    Task<EmpresaDTO?> ObterPorIdAsync(int id);
    Task<RetornoDTO<bool>> CriarAsync(EmpresaDTO dto);
    Task<RetornoDTO<bool>> AtualizarAsync(EmpresaDTO dto);
}
