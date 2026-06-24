using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarbaAgenda.API.Controllers;

[ApiController, Route("api/[controller]")]
public class RoleController : ControllerBase
{
    private readonly IRoleBLL _bll;

    public RoleController(IRoleBLL bll)
        => _bll = bll;

#if !DEBUG
[Authorize]
#endif
    [HttpGet("Get")]
    public async Task<ActionResult<PagedResultDTO<RoleDTO>>> Get(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
        => Ok(await _bll.ObterPaginadoAsync(page, pageSize, search));

#if !DEBUG
[Authorize]
#endif
    [HttpGet("GetById/{id}")]
    public async Task<ActionResult<RoleDTO?>> GetById(string id)
        => Ok(await _bll.ObterPorIdAsync(id));

#if !DEBUG
[Authorize(Roles = "administrador")]
#endif
    [HttpPost("Cadastrar")]
    public async Task<ActionResult<RetornoDTO<bool>>> Post(RoleDTO dto)
        => Ok(await _bll.CriarAsync(dto));

#if !DEBUG
[Authorize(Roles = "administrador")]
#endif
    [HttpPut("Editar/{id}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Put(string id, RoleDTO dto)
    {
        dto.Id = id;
        return Ok(await _bll.AtualizarAsync(dto));
    }

#if !DEBUG
[Authorize(Roles = "administrador")]
#endif
    [HttpDelete("Deletar/{id}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Delete(string id)
        => Ok(await _bll.ExcluirAsync(id));
}
