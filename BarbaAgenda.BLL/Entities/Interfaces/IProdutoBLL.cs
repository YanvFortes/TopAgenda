using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;

namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IProdutoBLL
{
    Task<PagedResultDTO<ProdutoDTO>> ObterPaginadoAsync(
        int page,
        int size,
        string? search);

    Task<List<ProdutoDTO>> ObterAtivosAsync();
    Task<ProdutoDTO?> ObterPorIdAsync(int id);
    Task<RetornoDTO<bool>> CriarAsync(ProdutoDTO dto);
    Task<RetornoDTO<bool>> EditarAsync(int id, ProdutoDTO dto);
    Task<RetornoDTO<bool>> ExcluirAsync(int id);
}