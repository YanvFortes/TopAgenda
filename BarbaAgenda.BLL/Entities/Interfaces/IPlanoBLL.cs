using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;

namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IPlanoBLL
{
    Task<List<PlanoDTO>> ListarAsync();

    Task<PlanoDTO?> ObterAsync(int id);

    Task<RetornoDTO<bool>> SalvarAsync(PlanoDTO dto);

    Task<RetornoDTO<bool>> ExcluirAsync(int id);
}