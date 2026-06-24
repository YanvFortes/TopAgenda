using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Requests;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarbaAgenda.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioBLL _usuarioBll;

    public UsuariosController(IUsuarioBLL usuarioBll)
        => _usuarioBll = usuarioBll;

#if !DEBUG
    [Authorize (Roles = "administrador")]
#endif
    [HttpGet("Get")]
    public async Task<ActionResult<PagedResultDTO<UsuarioDTO>>> Listar(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var result = await _usuarioBll.ObterPaginadoAsync(page, pageSize, search);
        return Ok(result);
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("GetById/{id:int}")]
    public async Task<ActionResult<UsuarioDTO>> Obter(int id)
        => Ok(await _usuarioBll.ObterPorIdAsync(id));

#if !DEBUG
    [Authorize(Roles = "administrador")]
#endif
    [HttpPost("Cadastrar")]
    public async Task<ActionResult<RetornoDTO<bool>>> Cadastrar(
        [FromBody] UsuarioCriarRequestDTO dto)
    {
        var retorno = await _usuarioBll.CriarAsync(dto);
        return Ok(retorno);
    }

#if !DEBUG
    [Authorize(Roles = "administrador")]
#endif
    [HttpPut("Editar/{id:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Editar(
        int id,
        [FromBody] UsuarioEditarRequestDTO dto)
    {
        dto.Id = id;
        return Ok(await _usuarioBll.AtualizarAsync(dto));
    }

#if !DEBUG
    [Authorize(Roles = "administrador")]
#endif
    [HttpDelete("Deletar/{id:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Delete(int id)
        => Ok(await _usuarioBll.ExcluirAsync(id));
}