using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarbaAgenda.API.Controllers;

[ApiController, Route("api/[controller]")]
public class PlanoController : ControllerBase
{
    private readonly IPlanoBLL _bll;

    public PlanoController(IPlanoBLL bll)
        => _bll = bll;

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("Get")]
    public async Task<ActionResult<List<PlanoDTO>>> Get()
        => Ok(await _bll.ListarAsync());

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("GetById/{id:int}")]
    public async Task<ActionResult<PlanoDTO?>> GetById(int id)
        => Ok(await _bll.ObterAsync(id));

#if !DEBUG
    [Authorize(Roles = "administrador")]
#endif
    [HttpPost("Cadastrar")]
    public async Task<ActionResult<RetornoDTO<bool>>> Post(PlanoDTO dto)
        => Ok(await _bll.SalvarAsync(dto));

#if !DEBUG
    [Authorize(Roles = "administrador")]
#endif
    [HttpPut("Editar")]
    public async Task<ActionResult<RetornoDTO<bool>>> Put(PlanoDTO dto)
        => Ok(await _bll.SalvarAsync(dto));

#if !DEBUG
    [Authorize(Roles = "administrador")]
#endif
    [HttpDelete("Deletar/{id:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Delete(int id)
        => Ok(await _bll.ExcluirAsync(id));
}