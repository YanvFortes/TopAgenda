using BarbaAgenda.BLL.Entities.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarbaAgenda.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RelatorioController : ControllerBase
{
    private readonly IRelatorioBLL _relatorioBLL;

    public RelatorioController(IRelatorioBLL relatorioBLL)
    {
        _relatorioBLL = relatorioBLL;
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("Faturamento")]
    public async Task<IActionResult> RelatorioFaturamento(
        [FromQuery] DateTime inicio,
        [FromQuery] DateTime fim)
    {
        if (inicio > fim)
            return BadRequest("Data inicial não pode ser maior que a final.");

        var pdf = await _relatorioBLL
            .GerarRelatorioFaturamentoAsync(inicio, fim);

        return File(
            pdf,
            "application/pdf",
            $"relatorio-faturamento-{DateTime.Now:yyyyMMdd}.pdf"
        );
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("Comissoes")]
    public async Task<IActionResult> RelatorioComissoes(
    [FromQuery] DateTime inicio,
    [FromQuery] DateTime fim)
    {
        if (inicio > fim)
            return BadRequest("Data inicial não pode ser maior que a final.");

        var pdf = await _relatorioBLL.GerarRelatorioComissoesAsync(inicio, fim);

        return File(
            pdf,
            "application/pdf",
            $"relatorio-comissoes-{DateTime.Now:yyyyMMdd}.pdf");
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("Agendamentos")]
    public async Task<IActionResult> RelatorioAgendamentos(
    [FromQuery] DateTime inicio,
    [FromQuery] DateTime fim)
    {
        if (inicio > fim)
            return BadRequest("Data inicial não pode ser maior que a final.");

        var pdf = await _relatorioBLL.GerarRelatorioAgendamentosAsync(inicio, fim);

        return File(
            pdf,
            "application/pdf",
            $"relatorio-agendamentos-{DateTime.Now:yyyyMMdd}.pdf");
    }
}
