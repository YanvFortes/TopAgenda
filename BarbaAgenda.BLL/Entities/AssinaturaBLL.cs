using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Enums;

namespace BarbaAgenda.BLL.Entities;

public class AssinaturaBLL : IAssinaturaBLL
{
    private readonly IAssinaturaDAL _assinaturaDAL;
    private readonly IPlanoDAL _planoDAL;

    public AssinaturaBLL(IAssinaturaDAL assinaturaDAL, IPlanoDAL planoDAL)
    {
        _assinaturaDAL = assinaturaDAL;
        _planoDAL = planoDAL;
    }

    public async Task<AssinaturaDTO?> ObterPorEmpresaAsync(int empresaId)
    {
        return await _assinaturaDAL.ObterPorEmpresaAsync(empresaId);
    }

    public async Task CriarAssinaturaInicialAsync(int empresaId)
    {
        var possuiAssinatura = await _assinaturaDAL.EmpresaPossuiAssinaturaAsync(empresaId);

        if (possuiAssinatura)
            return;

        var plano = await _planoDAL.ObterPlanoPadraoAsync();

        if (plano == null)
            throw new Exception("Plano padrão não encontrado.");

        var agora = DateTime.UtcNow;

        var assinatura = new AssinaturaDTO
        {
            EmpresaId = empresaId,
            PlanoId = plano.Id,
            Status = StatusAssinatura.Trial,
            DataInicio = agora,
            ProximaCobranca = agora.AddDays(plano.TrialDias)
        };

        await _assinaturaDAL.CreateAsync(assinatura);
    }

    public async Task<bool> TrocarPlanoAsync(int empresaId, int planoId)
    {
        var assinatura = await _assinaturaDAL.ObterPorEmpresaAsync(empresaId);

        if (assinatura == null)
            return false;

        assinatura.PlanoId = planoId;
        assinatura.Status = StatusAssinatura.Ativa;

        await _assinaturaDAL.EditAsync(assinatura.Id, assinatura);

        return true;
    }

    public async Task<bool> AssinaturaAtivaAsync(int empresaId)
    {
        var assinatura = await _assinaturaDAL.ObterPorEmpresaAsync(empresaId);

        if (assinatura == null)
            return false;

        return assinatura.Status == StatusAssinatura.Trial
            || assinatura.Status == StatusAssinatura.Ativa;
    }

    public async Task VerificarAssinaturaAsync(int empresaId)
    {
        var assinatura = await _assinaturaDAL.ObterPorEmpresaAsync(empresaId);

        if (assinatura == null)
            return;

        var agora = DateTime.UtcNow;

        if (assinatura.Status == StatusAssinatura.Trial)
        {
            if (agora > assinatura.ProximaCobranca)
            {
                await _assinaturaDAL.AtualizarStatusAsync(
                    empresaId,
                    StatusAssinatura.Expirada
                );
            }

            return;
        }

        if (assinatura.Status == StatusAssinatura.Ativa)
        {
            if (agora > assinatura.ProximaCobranca)
            {
                await _assinaturaDAL.AtualizarStatusAsync(
                    empresaId,
                    StatusAssinatura.Atrasada
                );
            }
        }
    }

    public async Task<int?> ObterDiasRestantesTrialAsync(int empresaId)
    {
        var assinatura = await _assinaturaDAL.ObterPorEmpresaAsync(empresaId);

        if (assinatura == null)
            return null;

        if (assinatura.Status != StatusAssinatura.Trial)
            return null;

        var dias = (assinatura.ProximaCobranca - DateTime.UtcNow).Days;

        return dias < 0 ? 0 : dias;
    }
}
