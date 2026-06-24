using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class MovimentacaoEstoqueControllerTests
{
    private readonly Mock<IMovimentacaoEstoqueBLL> _bll;
    private readonly MovimentacaoEstoqueController _controller;

    public MovimentacaoEstoqueControllerTests()
    {
        _bll = new Mock<IMovimentacaoEstoqueBLL>();
        _controller = new MovimentacaoEstoqueController(_bll.Object);
    }

    [Fact]
    public async Task PorProduto_ReturnsOk_ComLista()
    {
        var esperado = new List<MovimentacaoEstoqueDTO>
        {
            new MovimentacaoEstoqueDTO { ProdutoId = 1, Quantidade = 5 }
        };
        _bll.Setup(x => x.ObterPorProdutoAsync(1)).ReturnsAsync(esperado);

        var result = await _controller.PorProduto(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task Registrar_ReturnsOk()
    {
        var dto = new MovimentacaoEstoqueDTO { ProdutoId = 1, Quantidade = 10 };
        _bll.Setup(x => x.RegistrarMovimentacaoAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Registrar(dto);

        Assert.IsType<OkObjectResult>(result.Result);
    }
}
