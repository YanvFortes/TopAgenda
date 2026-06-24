using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarbaAgenda.API.Controllers;

[ApiController, Route("api/[controller]")]
public class FidelidadeClienteController : ControllerBase
{
    private readonly IFidelidadeClienteBLL _bll;

    public FidelidadeClienteController(IFidelidadeClienteBLL bll)
        => _bll = bll;

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("PorCliente/{clienteId:int}")]
    public async Task<ActionResult> PorCliente(int clienteId)
        => Ok(await _bll.ObterPorClienteAsync(clienteId));

#if !DEBUG
    [Authorize]
#endif
    [HttpPost("RegistrarServico/{clienteId:int}/{servicoId:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> RegistrarServico(
        int clienteId,
        int servicoId)
    {
        var result = await _bll.RegistrarServicoAsync(clienteId, servicoId);

        if (!result.Conteudo)
            return BadRequest(result);

        return Ok(result);
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpPatch("ConsumirPremio/{clienteId:int}/{servicoId:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> ConsumirPremio(
        int clienteId,
        int servicoId)
    {
        var result = await _bll.ConsumirPremioAsync(clienteId, servicoId);

        if (!result.Conteudo)
            return BadRequest(result);

        return Ok(result);
    }
}