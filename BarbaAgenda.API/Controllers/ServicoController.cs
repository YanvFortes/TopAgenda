using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarbaAgenda.API.Controllers;

[ApiController, Route("api/[controller]")]
public class ServicoController : ControllerBase
{
    private readonly IServicoBLL _bll;

    public ServicoController(IServicoBLL bll)
        => _bll = bll;

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("Get")]
    public async Task<ActionResult<PagedResultDTO<ServicoDTO>>> Get(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
        => Ok(await _bll.ObterPaginadoAsync(page, pageSize, search));

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("GetById/{id:int}")]
    public async Task<ActionResult<ServicoDTO?>> GetById(int id)
        => Ok(await _bll.ObterPorIdAsync(id));

#if !DEBUG
    [Authorize]
#endif
    [HttpPost("Cadastrar")]
    public async Task<ActionResult<RetornoDTO<bool>>> Post(ServicoDTO dto)
        => Ok(await _bll.CriarAsync(dto));

#if !DEBUG
    [Authorize]
#endif
    [HttpPut("Editar/{id:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Put(int id, ServicoDTO dto)
        => Ok(await _bll.EditarAsync(id, dto));

#if !DEBUG
    [Authorize]
#endif
    [HttpDelete("Deletar/{id:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Delete(int id)
        => Ok(await _bll.ExcluirAsync(id));
}