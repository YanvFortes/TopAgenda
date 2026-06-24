using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarbaAgenda.API.Controllers;

[ApiController, Route("api/[controller]")]
public class FuncionarioController : ControllerBase
{
    private readonly IFuncionarioBLL _bll;

    public FuncionarioController(IFuncionarioBLL bll)
        => _bll = bll;

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("Get")]
    public async Task<ActionResult<PagedResultDTO<FuncionarioDTO>>> Get(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
        => Ok(await _bll.ObterPaginadoAsync(page, pageSize, search));

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("GetById/{id:int}")]
    public async Task<ActionResult<FuncionarioDTO?>> GetById(int id)
        => Ok(await _bll.ObterPorIdAsync(id));

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("Ativos")]
    public async Task<ActionResult<List<FuncionarioDTO>>> Ativos()
        => Ok(await _bll.ObterAtivosAsync());

#if !DEBUG
    [Authorize]
#endif
    [HttpPost("Cadastrar")]
    public async Task<ActionResult<RetornoDTO<bool>>> Post(FuncionarioDTO dto)
    {
        var result = await _bll.CriarAsync(dto);

        if (!result.Conteudo)
            return BadRequest(result);

        return Ok(result);
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpPut("Editar/{id:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Put(int id, FuncionarioDTO dto)
    {
        var result = await _bll.EditarAsync(id, dto);

        if (!result.Conteudo)
            return BadRequest(result);

        return Ok(result);
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpDelete("Deletar/{id:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Delete(int id)
    {
        var result = await _bll.ExcluirAsync(id);

        if (!result.Conteudo)
            return BadRequest(result);

        return Ok(result);
    }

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
}