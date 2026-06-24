using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;

namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IFuncionarioBloqueioBLL
{
    Task<List<FuncionarioBloqueioDTO>> ObterPorFuncionarioAsync(int funcionarioId);

    Task<RetornoDTO<bool>> CriarAsync(FuncionarioBloqueioDTO dto);

    Task<RetornoDTO<bool>> ExcluirAsync(int id);
}