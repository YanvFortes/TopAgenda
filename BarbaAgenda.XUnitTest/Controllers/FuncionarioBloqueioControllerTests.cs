using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class FuncionarioBloqueioControllerTests
{
    private readonly Mock<IFuncionarioBloqueioBLL> _bll;
    private readonly FuncionarioBloqueioController _controller;

    public FuncionarioBloqueioControllerTests()
    {
        _bll = new Mock<IFuncionarioBloqueioBLL>();
        _controller = new FuncionarioBloqueioController(_bll.Object);
    }

    [Fact]
    public async Task Obter_ReturnsOk_ComLista()
    {
        var esperado = new List<FuncionarioBloqueioDTO> { new FuncionarioBloqueioDTO { FuncionarioId = 1 } };
        _bll.Setup(x => x.ObterPorFuncionarioAsync(1)).ReturnsAsync(esperado);

        var result = await _controller.Obter(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task Criar_QuandoSucesso_ReturnsOk()
    {
        var dto = new FuncionarioBloqueioDTO { FuncionarioId = 1 };
        _bll.Setup(x => x.CriarAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Criar(dto);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Criar_QuandoFalha_ReturnsBadRequest()
    {
        var dto = new FuncionarioBloqueioDTO { FuncionarioId = 1 };
        _bll.Setup(x => x.CriarAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(false, "Conflito"));

        var result = await _controller.Criar(dto);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Excluir_QuandoSucesso_ReturnsOk()
    {
        _bll.Setup(x => x.ExcluirAsync(1)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Excluir(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Excluir_QuandoFalha_ReturnsBadRequest()
    {
        _bll.Setup(x => x.ExcluirAsync(99)).ReturnsAsync(new RetornoDTO<bool>(false, "Não encontrado"));

        var result = await _controller.Excluir(99);

        Assert.IsType<BadRequestObjectResult>(result);
    }
}
