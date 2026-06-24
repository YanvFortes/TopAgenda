using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarbaAgenda.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PerfilController : ControllerBase
{
    private readonly IPerfilBLL _bll;

    public PerfilController(IPerfilBLL bll)
    {
        _bll = bll;
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("Get")]
    public async Task<IActionResult> Obter()
    {
        var empresaId = HttpContext.User
            .Claims
            .FirstOrDefault(x => x.Type == "empresaId")?.Value;

        if (empresaId == null)
            return Unauthorized();

        var result = await _bll.ObterAsync(int.Parse(empresaId));

        return Ok(result);
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpPost("Salvar")]
    public async Task<IActionResult> Salvar([FromForm] PerfilDTO dto)
    {
        var result = await _bll.SalvarAsync(dto);

        if (!result.Conteudo)
            return BadRequest(result);

        return Ok(result);
    }
}