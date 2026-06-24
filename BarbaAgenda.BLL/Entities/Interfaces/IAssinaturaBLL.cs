using BarbaAgenda.DTO.Entities;

namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IAssinaturaBLL
{
    Task<AssinaturaDTO?> ObterPorEmpresaAsync(int empresaId);
    Task CriarAssinaturaInicialAsync(int empresaId);
    Task<bool> TrocarPlanoAsync(int empresaId, int planoId);
    Task<bool> AssinaturaAtivaAsync(int empresaId);
    Task<int?> ObterDiasRestantesTrialAsync(int empresaId);
    Task VerificarAssinaturaAsync(int empresaId);
}
