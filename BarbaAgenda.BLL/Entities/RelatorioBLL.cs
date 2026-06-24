using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Services.Interfaces;
using BarbaAgenda.BLL.Utils;
using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Enums;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace BarbaAgenda.BLL.Entities;

public class RelatorioBLL : IRelatorioBLL
{
    private readonly IAgendamentoDAL _agendamentoDAL;
    private readonly IUsuarioContexto _usuarioContexto;
    private readonly IRelatorioService _relatorioService;
    private readonly IEmpresaDAL _empresaDAL;
    private readonly IAssinaturaDAL _assinaturaDAL;

    public RelatorioBLL(
    IAgendamentoDAL agendamentoDAL,
    IUsuarioContexto usuarioContexto,
    IRelatorioService relatorioService,
    IEmpresaDAL empresaDAL,
    IAssinaturaDAL assinaturaDAL)
    {
        _agendamentoDAL = agendamentoDAL;
        _usuarioContexto = usuarioContexto;
        _relatorioService = relatorioService;
        _empresaDAL = empresaDAL;
        _assinaturaDAL = assinaturaDAL;
    }

    private IQueryable<Agendamento> ObterQueryBase(DateTime inicio, DateTime fim)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        return _agendamentoDAL
            .GetQuery(true)
            .Where(x =>
                x.EmpresaId == empresaId &&
                x.Inicio >= inicio &&
                x.Inicio <= fim);
    }

    public async Task<byte[]> GerarRelatorioFaturamentoAsync(DateTime inicio, DateTime fim)
    {
        inicio = DateTimeHelper.ToUtc(inicio);
        fim = DateTimeHelper.ToUtc(fim);

        var empresaId = _usuarioContexto.ObterEmpresaId();

        var assinatura = await _assinaturaDAL.ObterPorEmpresaAsync(empresaId!.Value);

        if (assinatura == null)
            throw new Exception("Assinatura não encontrada.");

        if (assinatura.PlanoId < 2)
            throw new Exception("Seu plano não possui acesso a relatórios.");

        var empresa = await _empresaDAL.GetByIdAsync(empresaId!.Value);

        var query = ObterQueryBase(inicio, fim)
            .Where(x => x.Status == StatusAgendamento.Finalizado);

        var dados = await query
            .Select(x => new
            {
                Data = x.Inicio,
                Cliente = x.Cliente!.Nome,
                Servico = x.Servico!.Nome,
                Valor = x.ValorServico
            })
            .ToListAsync();

        var rows = new StringBuilder();
        decimal total = 0;

        foreach (var item in dados)
        {
            rows.Append($"""
            <tr>
                <td>{DateTimeHelper.ToBrasil(item.Data):dd/MM/yyyy}</td>
                <td>{item.Cliente}</td>
                <td>{item.Servico}</td>
                <td class="value">R$ {item.Valor:N2}</td>
            </tr>
            """);

            total += item.Valor;
        }

        var basePath = Path.Combine(AppContext.BaseDirectory, "Reports");

        var layout = await File.ReadAllTextAsync(
            Path.Combine(basePath, "Templates", "Layout.html"),
            Encoding.UTF8);

        var header = await File.ReadAllTextAsync(
            Path.Combine(basePath, "Templates", "Header.html"),
            Encoding.UTF8);

        var footer = await File.ReadAllTextAsync(
            Path.Combine(basePath, "Templates", "Footer.html"),
            Encoding.UTF8);

        var content = await File.ReadAllTextAsync(
            Path.Combine(basePath, "Faturamento", "RelatorioFaturamento.html"),
            Encoding.UTF8);

        content = content
            .Replace("{{rows}}", rows.ToString())
            .Replace("{{total}}", total.ToString("N2"));

        header = header
            .Replace("{{empresaNome}}", empresa!.Nome)
            .Replace("{{titulo}}", "Faturamento")
            .Replace("{{dataGeracao}}", DateTimeHelper.ToBrasil(DateTime.UtcNow).ToString("dd/MM/yyyy HH:mm"));

        var html = layout
            .Replace("{{header}}", header)
            .Replace("{{content}}", content)
            .Replace("{{footer}}", footer);

        return await _relatorioService.GerarPdfAsync(html);
    }

    public async Task<byte[]> GerarRelatorioComissoesAsync(DateTime inicio, DateTime fim)
    {
        inicio = DateTimeHelper.ToUtc(inicio);
        fim = DateTimeHelper.ToUtc(fim);

        var empresaId = _usuarioContexto.ObterEmpresaId();

        var assinatura = await _assinaturaDAL.ObterPorEmpresaAsync(empresaId!.Value);

        if (assinatura == null)
            throw new Exception("Assinatura não encontrada.");

        if (assinatura.PlanoId < 2)
            throw new Exception("Seu plano não possui acesso a relatórios.");

        var empresa = await _empresaDAL.GetByIdAsync(empresaId!.Value);

        var dados = await _agendamentoDAL
            .GetQuery(true)
            .Where(x =>
                x.EmpresaId == empresaId &&
                x.Inicio >= inicio &&
                x.Inicio <= fim &&
                x.Status == StatusAgendamento.Finalizado)
            .Select(x => new
            {
                Funcionario = x.Funcionario!.Nome,
                Servico = x.Servico!.Nome,
                Data = x.Inicio,
                ValorServico = x.ValorServico,
                ValorComissao = x.ValorComissao
            })
            .OrderBy(x => x.Funcionario)
            .ThenBy(x => x.Data)
            .ToListAsync();

        var rows = new StringBuilder();
        decimal total = 0;

        foreach (var item in dados)
        {
            rows.Append($"""
        <tr>
            <td>{item.Funcionario}</td>
            <td>{item.Servico}</td>
            <td>{DateTimeHelper.ToBrasil(item.Data):dd/MM/yyyy}</td>
            <td class="value">R$ {item.ValorServico:N2}</td>
            <td class="value">R$ {item.ValorComissao:N2}</td>
        </tr>
        """);

            total += item.ValorComissao;
        }

        var basePath = Path.Combine(AppContext.BaseDirectory, "Reports");

        var layout = await File.ReadAllTextAsync(
            Path.Combine(basePath, "Templates", "Layout.html"), Encoding.UTF8);

        var header = await File.ReadAllTextAsync(
            Path.Combine(basePath, "Templates", "Header.html"), Encoding.UTF8);

        var footer = await File.ReadAllTextAsync(
            Path.Combine(basePath, "Templates", "Footer.html"), Encoding.UTF8);

        var content = await File.ReadAllTextAsync(
            Path.Combine(basePath, "Comissoes", "RelatorioComissoes.html"), Encoding.UTF8);

        content = content
            .Replace("{{rows}}", rows.ToString())
            .Replace("{{total}}", total.ToString("N2"));

        header = header
            .Replace("{{empresaNome}}", empresa!.Nome)
            .Replace("{{titulo}}", "Comissões")
            .Replace("{{dataGeracao}}", DateTimeHelper.ToBrasil(DateTime.UtcNow).ToString("dd/MM/yyyy HH:mm"));

        var html = layout
            .Replace("{{header}}", header)
            .Replace("{{content}}", content)
            .Replace("{{footer}}", footer);

        return await _relatorioService.GerarPdfAsync(html);
    }

    public async Task<byte[]> GerarRelatorioAgendamentosAsync(DateTime inicio, DateTime fim)
    {
        inicio = DateTimeHelper.ToUtc(inicio);
        fim = DateTimeHelper.ToUtc(fim);

        var empresaId = _usuarioContexto.ObterEmpresaId();

        var assinatura = await _assinaturaDAL.ObterPorEmpresaAsync(empresaId!.Value);

        if (assinatura == null)
            throw new Exception("Assinatura não encontrada.");

        if (assinatura.PlanoId < 2)
            throw new Exception("Seu plano não possui acesso a relatórios.");

        var empresa = await _empresaDAL.GetByIdAsync(empresaId!.Value);

        var agendamentos = await _agendamentoDAL
            .GetQuery(true)
            .Where(x =>
                x.EmpresaId == empresaId &&
                x.Inicio >= inicio &&
                x.Inicio <= fim)
            .Select(x => new
            {
                Status = x.Status,
                Servico = x.Servico!.Nome,
                Funcionario = x.Funcionario!.Nome,
                Cliente = x.Cliente!.Nome
            })
            .ToListAsync();

        var total = agendamentos.Count;
        var finalizados = agendamentos.Count(x => x.Status == StatusAgendamento.Finalizado);
        var cancelados = agendamentos.Count(x => x.Status == StatusAgendamento.Cancelado);
        var naoCompareceram = agendamentos.Count(x => x.Status == StatusAgendamento.NaoCompareceu);
        var pendentes = total - finalizados - cancelados - naoCompareceram;

        var resumo = $"""
    <tr>
        <td class="value">{total}</td>
        <td class="value">{finalizados}</td>
        <td class="value">{cancelados}</td>
        <td class="value">{naoCompareceram}</td>
        <td class="value">{pendentes}</td>
    </tr>
    """;

        var rowsServicos = new StringBuilder();
        var servicos = agendamentos
            .Where(x => x.Status == StatusAgendamento.Finalizado)
            .GroupBy(x => x.Servico)
            .OrderByDescending(x => x.Count())
            .Take(10);

        foreach (var s in servicos)
            rowsServicos.Append($"""
        <tr>
            <td>{s.Key}</td>
            <td class="value">{s.Count()}</td>
        </tr>
        """);

        var rowsFuncionarios = new StringBuilder();
        var funcionarios = agendamentos
            .Where(x => x.Status == StatusAgendamento.Finalizado)
            .GroupBy(x => x.Funcionario)
            .OrderByDescending(x => x.Count())
            .Take(10);

        foreach (var f in funcionarios)
            rowsFuncionarios.Append($"""
        <tr>
            <td>{f.Key}</td>
            <td class="value">{f.Count()}</td>
        </tr>
        """);

        var rowsClientesFrequentes = new StringBuilder();
        var clientesFrequentes = agendamentos
            .Where(x => x.Status == StatusAgendamento.Finalizado)
            .GroupBy(x => x.Cliente)
            .OrderByDescending(x => x.Count())
            .Take(10);

        foreach (var c in clientesFrequentes)
            rowsClientesFrequentes.Append($"""
        <tr>
            <td>{c.Key}</td>
            <td class="value">{c.Count()}</td>
        </tr>
        """);

        var rowsClientesCancelamentos = new StringBuilder();
        var clientesCancelamentos = agendamentos
            .Where(x => x.Status == StatusAgendamento.Cancelado)
            .GroupBy(x => x.Cliente)
            .OrderByDescending(x => x.Count())
            .Take(10);

        foreach (var c in clientesCancelamentos)
            rowsClientesCancelamentos.Append($"""
        <tr>
            <td>{c.Key}</td>
            <td class="value">{c.Count()}</td>
        </tr>
        """);

        var basePath = Path.Combine(AppContext.BaseDirectory, "Reports");

        var layout = await File.ReadAllTextAsync(
            Path.Combine(basePath, "Templates", "Layout.html"),
            new UTF8Encoding(false));

        var header = await File.ReadAllTextAsync(
            Path.Combine(basePath, "Templates", "Header.html"),
            new UTF8Encoding(false));

        var footer = await File.ReadAllTextAsync(
            Path.Combine(basePath, "Templates", "Footer.html"),
            new UTF8Encoding(false));

        var content = await File.ReadAllTextAsync(
            Path.Combine(basePath, "Comissoes", "RelatorioComissoes.html"),
            new UTF8Encoding(false));

        content = content
            .Replace("{{resumo}}", resumo)
            .Replace("{{rowsServicos}}", rowsServicos.ToString())
            .Replace("{{rowsFuncionarios}}", rowsFuncionarios.ToString())
            .Replace("{{rowsClientesFrequentes}}", rowsClientesFrequentes.ToString())
            .Replace("{{rowsClientesCancelamentos}}", rowsClientesCancelamentos.ToString());

        header = header
            .Replace("{{empresaNome}}", empresa!.Nome)
            .Replace("{{titulo}}", "Agendamentos")
            .Replace("{{dataGeracao}}", DateTimeHelper.ToBrasil(DateTime.UtcNow).ToString("dd/MM/yyyy HH:mm"));

        var html = layout
            .Replace("{{header}}", header)
            .Replace("{{content}}", content)
            .Replace("{{footer}}", footer);

        return await _relatorioService.GerarPdfAsync(html);
    }
}