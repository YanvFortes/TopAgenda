using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarbaAgenda.API.Controllers;


[ApiController, Route("api/[controller]")]
public class FuncionarioServicoController : ControllerBase
{
    private readonly IFuncionarioServicoBLL _bll;

    public FuncionarioServicoController(IFuncionarioServicoBLL bll)
        => _bll = bll;

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("PorFuncionario/{funcionarioId:int}")]
    public async Task<ActionResult<List<FuncionarioServicoDTO>>> PorFuncionario(int funcionarioId)
        => Ok(await _bll.ObterPorFuncionarioAsync(funcionarioId));

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("Configuracao/{funcionarioId:int}")]
    public async Task<ActionResult<List<FuncionarioServicoConfigDTO>>> Configuracao(int funcionarioId)
        => Ok(await _bll.ObterConfiguracaoAsync(funcionarioId));

#if !DEBUG
    [Authorize]
#endif
    [HttpPost("Vincular")]
    public async Task<ActionResult<RetornoDTO<bool>>> Vincular(FuncionarioServicoDTO dto)
        => Ok(await _bll.VincularServicoAsync(dto));

#if !DEBUG
    [Authorize]
#endif
    [HttpPut("Editar")]
    public async Task<ActionResult<RetornoDTO<bool>>> Editar(FuncionarioServicoDTO dto)
        => Ok(await _bll.AtualizarServicoAsync(dto));

#if !DEBUG
    [Authorize]
#endif
    [HttpDelete("Remover/{funcionarioId:int}/{servicoId:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Remover(int funcionarioId, int servicoId)
        => Ok(await _bll.RemoverServicoAsync(funcionarioId, servicoId));
}