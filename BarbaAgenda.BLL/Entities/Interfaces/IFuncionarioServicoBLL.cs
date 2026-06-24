using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;

namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IFuncionarioServicoBLL
{
    Task<List<FuncionarioServicoConfigDTO>> ObterConfiguracaoAsync(int funcionarioId);
    Task<List<FuncionarioServicoDTO>> ObterPorFuncionarioAsync(int funcionarioId);
    Task<RetornoDTO<bool>> VincularServicoAsync(FuncionarioServicoDTO dto);
    Task<RetornoDTO<bool>> AtualizarServicoAsync(FuncionarioServicoDTO dto);
    Task<RetornoDTO<bool>> RemoverServicoAsync(int funcionarioId, int servicoId);
}
