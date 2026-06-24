using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Dashboard;
using BarbaAgenda.DTO.Enums;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.BLL.Entities;

public class DashboardBLL : IDashboardBLL
{
    private readonly IAgendamentoDAL _agendamentoDAL;
    private readonly IUsuarioContexto _usuarioContexto;

    public DashboardBLL(
        IAgendamentoDAL agendamentoDAL,
        IUsuarioContexto usuarioContexto)
    {
        _agendamentoDAL = agendamentoDAL;
        _usuarioContexto = usuarioContexto;
    }

    private IQueryable<Agendamento> ObterQueryBase(DateTime inicio, DateTime fim)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        return _agendamentoDAL.GetQuery(true)
            .Where(x =>
                x.EmpresaId == empresaId &&
                x.Inicio >= inicio &&
                x.Inicio <= fim);
    }

    public async Task<DashboardResumoDTO> ObterResumoAsync(DateTime inicio, DateTime fim)
    {
        var query = ObterQueryBase(inicio, fim);

        var finalizados = query.Where(x => x.Status == StatusAgendamento.Finalizado);

        var receitaTotal = await finalizados
            .SumAsync(x => (decimal?)x.ValorServico) ?? 0;

        var totalFinalizados = await finalizados.CountAsync();

        var totalAgendamentos = await query.CountAsync();

        var totalCancelados = await query
            .CountAsync(x => x.Status == StatusAgendamento.Cancelado);

        var totalNaoCompareceu = await query
            .CountAsync(x => x.Status == StatusAgendamento.NaoCompareceu);

        return new DashboardResumoDTO
        {
            ReceitaTotal = receitaTotal,
            TotalAgendamentos = totalAgendamentos,
            TicketMedio = totalFinalizados == 0 ? 0 : receitaTotal / totalFinalizados,
            TotalCancelados = totalCancelados,
            TotalNaoCompareceu = totalNaoCompareceu
        };
    }

    public async Task<List<ReceitaPorDiaDTO>> ReceitaPorDiaAsync(DateTime inicio, DateTime fim)
    {
        var query = ObterQueryBase(inicio, fim);

        return await query
            .Where(x => x.Status == StatusAgendamento.Finalizado)
            .GroupBy(x => x.Inicio.Date)
            .Select(g => new ReceitaPorDiaDTO
            {
                Data = g.Key,
                Receita = g.Sum(x => (decimal?)x.ValorServico) ?? 0
            })
            .OrderBy(x => x.Data)
            .ToListAsync();
    }

    public async Task<List<ReceitaPorFuncionarioDTO>> ReceitaPorFuncionarioAsync(DateTime inicio, DateTime fim)
    {
        var query = ObterQueryBase(inicio, fim);

        return await query
            .Where(x => x.Status == StatusAgendamento.Finalizado)
            .GroupBy(x => new { x.FuncionarioId, x.Funcionario!.Nome })
            .Select(g => new ReceitaPorFuncionarioDTO
            {
                Funcionario = g.Key.Nome,
                Receita = g.Sum(x =>
                    (decimal?)x.ValorServico -
                    ((decimal?)x.ValorComissao ?? 0)) ?? 0
            })
            .OrderByDescending(x => x.Receita)
            .ToListAsync();
    }

    public async Task<List<ServicoRankingDTO>> ServicosMaisVendidosAsync(DateTime inicio, DateTime fim)
    {
        var query = ObterQueryBase(inicio, fim);

        return await query
            .Where(x => x.Status == StatusAgendamento.Finalizado)
            .GroupBy(x => new { x.ServicoId, x.Servico!.Nome })
            .Select(g => new ServicoRankingDTO
            {
                Servico = g.Key.Nome,
                Quantidade = g.Count(),
                Receita = g.Sum(x => (decimal?)x.ValorServico) ?? 0
            })
            .OrderByDescending(x => x.Quantidade)
            .ToListAsync();
    }

    public async Task<StatusAgendamentoResumoDTO> StatusResumoAsync(DateTime inicio, DateTime fim)
    {
        var query = ObterQueryBase(inicio, fim);

        var finalizados = await query.CountAsync(x => x.Status == StatusAgendamento.Finalizado);
        var cancelados = await query.CountAsync(x => x.Status == StatusAgendamento.Cancelado);
        var naoCompareceu = await query.CountAsync(x => x.Status == StatusAgendamento.NaoCompareceu);
        var pendentes = await query.CountAsync(x => x.Status == StatusAgendamento.Pendente);

        return new StatusAgendamentoResumoDTO
        {
            Finalizados = finalizados,
            Cancelados = cancelados,
            NaoCompareceu = naoCompareceu,
            Pendentes = pendentes
        };
    }
}