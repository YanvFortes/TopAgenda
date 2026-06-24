using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Requests;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BarbaAgenda.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AutenticacaoController : ControllerBase
{
    private readonly IAutenticacaoBLL BLL;

    public AutenticacaoController(IAutenticacaoBLL bll)
    {
        BLL = bll;
    }

    [AllowAnonymous]
    [HttpPost("Login")]
    public async Task<IActionResult> Login(AutenticacaoDTO entrada)
    {
        var ret = await BLL.Login(entrada);

        return ret.Mensagem switch
        {
            "ok" => Ok(ret),
            _ => Unauthorized(ret)
        };
    }

    [AllowAnonymous]
    [HttpPost("Register")]
    public async Task<IActionResult> Register(RegisterRequestDTO dto)
    {
        var result = await BLL.RegisterAsync(dto);

        if (result.Mensagem != "ok")
            return BadRequest(result);

        return Ok(result);
    }

    [AllowAnonymous]
    [HttpPost("EsqueciSenha")]
    public async Task<IActionResult> EsqueciSenha([FromBody] string email)
    {
        var result = await BLL.EsqueciSenhaAsync(email);

        if (!result.Conteudo)
            return BadRequest(result);

        return Ok(result);
    }

    [AllowAnonymous]
    [HttpPost("ResetarSenha")]
    public async Task<IActionResult> ResetarSenha(ResetSenhaRequestDTO dto)
    {
        var result = await BLL.ResetarSenhaAsync(
            dto.Email,
            dto.Token,
            dto.NovaSenha);

        if (!result.Conteudo)
            return BadRequest(result);

        return Ok(result);
    }

    [Authorize]
    [HttpPost("TrocarSenha")]
    public async Task<IActionResult> TrocarSenha(TrocarSenhaRequestDTO dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var result = await BLL.TrocarSenhaAsync(userId, dto);

        if (!result.Conteudo)
            return BadRequest(result);

        return Ok(result);
    }
}