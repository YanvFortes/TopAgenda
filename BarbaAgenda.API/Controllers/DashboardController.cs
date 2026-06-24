using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarbaAgenda.API.Controllers;

[ApiController, Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardBLL _bll;

    public DashboardController(IDashboardBLL bll)
        => _bll = bll;

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("Resumo")]
    public async Task<ActionResult<DashboardResumoDTO>> Resumo(
        [FromQuery] DateTime inicio,
        [FromQuery] DateTime fim)
        => Ok(await _bll.ObterResumoAsync(inicio, fim));

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("ReceitaPorDia")]
    public async Task<ActionResult<List<ReceitaPorDiaDTO>>> ReceitaPorDia(
        [FromQuery] DateTime inicio,
        [FromQuery] DateTime fim)
        => Ok(await _bll.ReceitaPorDiaAsync(inicio, fim));

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("ReceitaPorFuncionario")]
    public async Task<ActionResult<List<ReceitaPorFuncionarioDTO>>> ReceitaPorFuncionario(
        [FromQuery] DateTime inicio,
        [FromQuery] DateTime fim)
        => Ok(await _bll.ReceitaPorFuncionarioAsync(inicio, fim));

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("ServicosMaisVendidos")]
    public async Task<ActionResult<List<ServicoRankingDTO>>> ServicosMaisVendidos(
        [FromQuery] DateTime inicio,
        [FromQuery] DateTime fim)
        => Ok(await _bll.ServicosMaisVendidosAsync(inicio, fim));

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("StatusResumo")]
    public async Task<ActionResult<StatusAgendamentoResumoDTO>> StatusResumo(
        [FromQuery] DateTime inicio,
        [FromQuery] DateTime fim)
        => Ok(await _bll.StatusResumoAsync(inicio, fim));
}