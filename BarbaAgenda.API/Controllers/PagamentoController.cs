using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Requests;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarbaAgenda.API.Controllers;

[ApiController]
[Route("api/pagamentos")]
public class PagamentoController : ControllerBase
{
    private readonly IPagamentoBLL _pagamentoBLL;

    public PagamentoController(IPagamentoBLL pagamentoBLL)
    {
        _pagamentoBLL = pagamentoBLL;
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpPost("Assinar")]
    public async Task<ActionResult<RetornoDTO<bool>>> AssinarPlano(
        [FromBody] CriarAssinaturaRequestDTO request)
    {
        var result = await _pagamentoBLL.CriarAssinaturaPlanoAsync(
            request.PlanoId,
            request.Cartao
        );

        if (!result.Conteudo)
            return BadRequest(result);

        return Ok(result);
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpPost("TrocarPlano")]
    public async Task<ActionResult<RetornoDTO<bool>>> TrocarPlano(
        [FromBody] int planoId)
    {
        var result = await _pagamentoBLL.AtualizarPlanoAsync(planoId);

        if (!result.Conteudo)
            return BadRequest(result);

        return Ok(result);
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpPost("AtualizarCartao")]
    public async Task<ActionResult<RetornoDTO<bool>>> AtualizarCartao(
        [FromBody] CartaoDTO cartao)
    {
        var result = await _pagamentoBLL.AtualizarCartaoAsync(cartao);

        if (!result.Conteudo)
            return BadRequest(result);

        return Ok(result);
    }
}