using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarbaAgenda.API.Controllers;

[ApiController, Route("api/[controller]")]
public class EmpresaController : ControllerBase
{
    private readonly IEmpresaBLL _bll;

    public EmpresaController(IEmpresaBLL bll)
        => _bll = bll;

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("ObterEmpresa")]
    public async Task<IActionResult> Obter()
    {
        var empresaId = HttpContext.User
            .Claims
            .FirstOrDefault(x => x.Type == "empresaId")?.Value;

        if (empresaId == null)
            return Unauthorized();

        var result = await _bll.ObterPorIdAsync(int.Parse(empresaId));

        return Ok(result);
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("Get")]
    public async Task<ActionResult<PagedResultDTO<EmpresaDTO>>> Get(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
        => Ok(await _bll.ObterPaginadoAsync(page, pageSize, search));

#if !DEBUG
    [Authorize]
#endif
    [HttpPut("Editar")]
    public async Task<ActionResult<RetornoDTO<bool>>> Editar(EmpresaDTO dto)
    {
        var result = await _bll.AtualizarAsync(dto);

        if (!result.Conteudo)
            return BadRequest(result);

        return Ok(result);
    }
}