using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController, Route("api/[controller]")]
public class FuncionarioBloqueioController : ControllerBase
{
    private readonly IFuncionarioBloqueioBLL _bll;

    public FuncionarioBloqueioController(IFuncionarioBloqueioBLL bll)
    {
        _bll = bll;
    }

    [HttpGet("{funcionarioId}")]
    public async Task<IActionResult> Obter(int funcionarioId)
    {
        var result = await _bll.ObterPorFuncionarioAsync(funcionarioId);
        return Ok(result);
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpPost("Criar")]
    public async Task<IActionResult> Criar([FromBody] FuncionarioBloqueioDTO dto)
    {
        var result = await _bll.CriarAsync(dto);

        if (!result.Conteudo)
            return BadRequest(result);

        return Ok(result);
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(int id)
    {
        var result = await _bll.ExcluirAsync(id);

        if (!result.Conteudo)
            return BadRequest(result);

        return Ok(result);
    }
}