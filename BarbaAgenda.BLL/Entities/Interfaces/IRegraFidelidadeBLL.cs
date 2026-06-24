using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;

namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IRegraFidelidadeBLL
{
    Task<List<RegraFidelidadeDTO>> ObterPorServicoAsync(int servicoId);

    Task<RetornoDTO<bool>> CriarAsync(RegraFidelidadeDTO dto);

    Task<RetornoDTO<bool>> EditarAsync(int id, RegraFidelidadeDTO dto);

    Task<RetornoDTO<bool>> AtivarAsync(int id);

    Task<RetornoDTO<bool>> DesativarAsync(int id);

    Task<RetornoDTO<bool>> ExcluirAsync(int id);
}