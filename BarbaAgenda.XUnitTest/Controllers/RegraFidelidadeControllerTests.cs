using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class RegraFidelidadeControllerTests
{
    private readonly Mock<IRegraFidelidadeBLL> _bll;
    private readonly RegraFidelidadeController _controller;

    public RegraFidelidadeControllerTests()
    {
        _bll = new Mock<IRegraFidelidadeBLL>();
        _controller = new RegraFidelidadeController(_bll.Object);
    }

    [Fact]
    public async Task PorServico_ReturnsOk_ComLista()
    {
        var esperado = new List<RegraFidelidadeDTO> { new RegraFidelidadeDTO { ServicoId = 1 } };
        _bll.Setup(x => x.ObterPorServicoAsync(1)).ReturnsAsync(esperado);

        var result = await _controller.PorServico(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task Post_ReturnsOk()
    {
        var dto = new RegraFidelidadeDTO { ServicoId = 1 };
        _bll.Setup(x => x.CriarAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Post(dto);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Put_ReturnsOk()
    {
        var dto = new RegraFidelidadeDTO { ServicoId = 1 };
        _bll.Setup(x => x.EditarAsync(1, dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Put(1, dto);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Ativar_ReturnsOk()
    {
        _bll.Setup(x => x.AtivarAsync(1)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Ativar(1);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Desativar_ReturnsOk()
    {
        _bll.Setup(x => x.DesativarAsync(1)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Desativar(1);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Delete_ReturnsOk()
    {
        _bll.Setup(x => x.ExcluirAsync(1)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Delete(1);

        Assert.IsType<OkObjectResult>(result.Result);
    }
}
