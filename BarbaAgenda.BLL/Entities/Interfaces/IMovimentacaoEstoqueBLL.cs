using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;

namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IMovimentacaoEstoqueBLL
{
    Task<List<MovimentacaoEstoqueDTO>> ObterPorProdutoAsync(int produtoId);

    Task<RetornoDTO<bool>> RegistrarMovimentacaoAsync(MovimentacaoEstoqueDTO dto);
}
