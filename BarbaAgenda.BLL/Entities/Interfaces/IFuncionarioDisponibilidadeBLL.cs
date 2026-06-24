using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;

namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IFuncionarioDisponibilidadeBLL
{
    Task<List<FuncionarioDisponibilidadeDTO>> ObterPorFuncionarioAsync(int funcionarioId);
    Task<RetornoDTO<bool>> CriarAsync(FuncionarioDisponibilidadeDTO dto);
    Task<RetornoDTO<bool>> SalvarSemanaAsync(FuncionarioDisponibilidadeSemanaDTO dto);
    Task<RetornoDTO<bool>> ExcluirAsync(int id);
}
