using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DTO.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarbaAgenda.API.Controllers;

[ApiController, Route("api/[controller]")]
public class AssinaturaController : ControllerBase
{
    private readonly IAssinaturaBLL _bll;
    private readonly IUsuarioContexto _usuarioContexto;

    public AssinaturaController(
        IAssinaturaBLL bll,
        IUsuarioContexto usuarioContexto)
    {
        _bll = bll;
        _usuarioContexto = usuarioContexto;
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("Get")]
    public async Task<ActionResult<AssinaturaDTO?>> Get()
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        if (empresaId == null)
            return BadRequest("Empresa inválida.");

        return Ok(await _bll.ObterPorEmpresaAsync(empresaId.Value));
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("Status")]
    public async Task<ActionResult<bool>> Status()
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        if (empresaId == null)
            return BadRequest("Empresa inválida.");

        return Ok(await _bll.AssinaturaAtivaAsync(empresaId.Value));
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpPost("TrocarPlano/{planoId:int}")]
    public async Task<ActionResult<bool>> TrocarPlano(int planoId)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        if (empresaId == null)
            return BadRequest("Empresa inválida.");

        return Ok(await _bll.TrocarPlanoAsync(empresaId.Value, planoId));
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("VerificarTrial")]
    public async Task<ActionResult<int>> VerificarTrial()
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        if (empresaId == null)
            return BadRequest("Empresa inválida.");

        return Ok(await _bll.ObterDiasRestantesTrialAsync(empresaId.Value));
    }
}