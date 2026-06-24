using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.BLL.Utils;

public class PlanoUtils : IPlanoUtils
{
    private readonly IAssinaturaDAL _assinaturaDAL;
    private readonly IPlanoDAL _planoDAL;
    private readonly IFuncionarioDAL _funcionarioDAL;
    private readonly IServicoDAL _servicoDAL;
    private readonly IAgendamentoDAL _agendamentoDAL;

    public PlanoUtils(
        IAssinaturaDAL assinaturaDAL,
        IPlanoDAL planoDAL,
        IFuncionarioDAL funcionarioDAL,
        IServicoDAL servicoDAL,
        IAgendamentoDAL agendamentoDAL)
    {
        _assinaturaDAL = assinaturaDAL;
        _planoDAL = planoDAL;
        _funcionarioDAL = funcionarioDAL;
        _servicoDAL = servicoDAL;
        _agendamentoDAL = agendamentoDAL;
    }

    private async Task<PlanoDTO?> ObterPlanoAsync(int empresaId)
    {
        var assinatura = await _assinaturaDAL.ObterPorEmpresaAsync(empresaId);

        if (assinatura == null)
            return null;

        return await _planoDAL.GetQuery(true)
            .Where(x => x.Id == assinatura.PlanoId)
            .Select(x => new PlanoDTO
            {
                Id = x.Id,
                LimiteFuncionarios = x.LimiteFuncionarios,
                LimiteServicos = x.LimiteServicos,
                LimiteAgendamentosMes = x.LimiteAgendamentosMes
            })
            .FirstOrDefaultAsync();
    }

    public async Task<RetornoDTO<bool>> PodeCriarFuncionarioAsync(int empresaId)
    {
        var plano = await ObterPlanoAsync(empresaId);

        if (plano == null)
            return new(false, "Plano não encontrado.");

        var total = await _funcionarioDAL.GetQuery(true)
            .CountAsync(x => x.EmpresaId == empresaId && x.Ativo);

        if (total >= plano.LimiteFuncionarios)
            return new(false, "Limite de funcionários do plano atingido.");

        return new(true, "");
    }

    public async Task<RetornoDTO<bool>> PodeCriarServicoAsync(int empresaId)
    {
        var plano = await ObterPlanoAsync(empresaId);

        if (plano == null)
            return new(false, "Plano não encontrado.");

        var total = await _servicoDAL.GetQuery(true)
            .CountAsync(x => x.EmpresaId == empresaId && x.Ativo);

        if (total >= plano.LimiteServicos)
            return new(false, "Limite de serviços do plano atingido.");

        return new(true, "");
    }

    public async Task<RetornoDTO<bool>> PodeCriarAgendamentoAsync(int empresaId)
    {
        var plano = await ObterPlanoAsync(empresaId);

        if (plano == null)
            return new(false, "Plano não encontrado.");

        var inicioMes = new DateTime(
               DateTime.UtcNow.Year,
               DateTime.UtcNow.Month,
               1,
               0, 0, 0,
               DateTimeKind.Utc);

        var fimMes = inicioMes.AddMonths(1);

        var total = await _agendamentoDAL.GetQuery(true)
            .CountAsync(x =>
                x.EmpresaId == empresaId &&
                x.DataCriacao >= inicioMes &&
                x.DataCriacao < fimMes);

        if (total >= plano.LimiteAgendamentosMes)
            return new(false, "Limite de agendamentos do mês atingido.");

        return new(true, "");
    }
}
