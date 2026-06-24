using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;

namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IPerfilBLL
{
    Task<PerfilDTO?> ObterAsync(int empresaId);

    Task<RetornoDTO<bool>> SalvarAsync(PerfilDTO dto);
}
