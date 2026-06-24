using BarbaAgenda.DTO.Utils;

namespace BarbaAgenda.BLL.Utils.Interfaces;

public interface IPlanoUtils
{
    Task<RetornoDTO<bool>> PodeCriarFuncionarioAsync(int empresaId);

    Task<RetornoDTO<bool>> PodeCriarServicoAsync(int empresaId);

    Task<RetornoDTO<bool>> PodeCriarAgendamentoAsync(int empresaId);
}
