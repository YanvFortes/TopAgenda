using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarbaAgenda.API.Controllers;

[ApiController, Route("api/[controller]")]
public class RegraFidelidadeController : ControllerBase
{
    private readonly IRegraFidelidadeBLL _bll;

    public RegraFidelidadeController(IRegraFidelidadeBLL bll)
        => _bll = bll;

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("PorServico/{servicoId:int}")]
    public async Task<ActionResult<List<RegraFidelidadeDTO>>> PorServico(int servicoId)
        => Ok(await _bll.ObterPorServicoAsync(servicoId));

#if !DEBUG
    [Authorize]
#endif
    [HttpPost("Cadastrar")]
    public async Task<ActionResult<RetornoDTO<bool>>> Post(RegraFidelidadeDTO dto)
        => Ok(await _bll.CriarAsync(dto));

#if !DEBUG
    [Authorize]
#endif
    [HttpPut("Editar/{id:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Put(int id, RegraFidelidadeDTO dto)
        => Ok(await _bll.EditarAsync(id, dto));

#if !DEBUG
    [Authorize]
#endif
    [HttpPatch("Ativar/{id:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Ativar(int id)
        => Ok(await _bll.AtivarAsync(id));

#if !DEBUG
    [Authorize]
#endif
    [HttpPatch("Desativar/{id:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Desativar(int id)
        => Ok(await _bll.DesativarAsync(id));

#if !DEBUG
    [Authorize]
#endif
    [HttpDelete("Deletar/{id:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Delete(int id)
        => Ok(await _bll.ExcluirAsync(id));
}