using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarbaAgenda.API.Controllers;

[ApiController, Route("api/[controller]")]
public class FuncionarioDisponibilidadeController : ControllerBase
{
    private readonly IFuncionarioDisponibilidadeBLL _bll;

    public FuncionarioDisponibilidadeController(IFuncionarioDisponibilidadeBLL bll)
        => _bll = bll;

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("PorFuncionario/{funcionarioId:int}")]
    public async Task<ActionResult<List<FuncionarioDisponibilidadeDTO>>> PorFuncionario(int funcionarioId)
        => Ok(await _bll.ObterPorFuncionarioAsync(funcionarioId));

#if !DEBUG
    [Authorize]
#endif
    [HttpPost("Cadastrar")]
    public async Task<ActionResult<RetornoDTO<bool>>> Cadastrar(
        [FromBody] FuncionarioDisponibilidadeDTO dto)
        => Ok(await _bll.CriarAsync(dto));


    [HttpPost("SalvarSemana")]
    public async Task<IActionResult> SalvarSemana(
    [FromBody] FuncionarioDisponibilidadeSemanaDTO dto)
    {
        return Ok(await _bll.SalvarSemanaAsync(dto));
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpDelete("Deletar/{id:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Delete(int id)
        => Ok(await _bll.ExcluirAsync(id));
}