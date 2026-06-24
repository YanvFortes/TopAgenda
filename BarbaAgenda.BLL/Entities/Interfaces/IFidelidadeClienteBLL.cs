using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;

namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IFidelidadeClienteBLL
{
    Task<List<FidelidadeClienteDTO>> ObterPorClienteAsync(int clienteId);

    Task<RetornoDTO<bool>> RegistrarServicoAsync(int clienteId, int servicoId);

    Task<RetornoDTO<bool>> ConsumirPremioAsync(int clienteId, int servicoId);
}
