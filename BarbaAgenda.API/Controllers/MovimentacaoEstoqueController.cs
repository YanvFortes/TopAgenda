using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarbaAgenda.API.Controllers;

[ApiController, Route("api/[controller]")]
public class MovimentacaoEstoqueController : ControllerBase
{
    private readonly IMovimentacaoEstoqueBLL _bll;

    public MovimentacaoEstoqueController(IMovimentacaoEstoqueBLL bll)
        => _bll = bll;

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("PorProduto/{produtoId:int}")]
    public async Task<ActionResult<List<MovimentacaoEstoqueDTO>>> PorProduto(int produtoId)
        => Ok(await _bll.ObterPorProdutoAsync(produtoId));

#if !DEBUG
    [Authorize]
#endif
    [HttpPost("Registrar")]
    public async Task<ActionResult<RetornoDTO<bool>>> Registrar(
        MovimentacaoEstoqueDTO dto)
        => Ok(await _bll.RegistrarMovimentacaoAsync(dto));
}