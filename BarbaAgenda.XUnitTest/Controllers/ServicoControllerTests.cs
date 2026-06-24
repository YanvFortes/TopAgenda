using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class ServicoControllerTests
{
    private readonly Mock<IServicoBLL> _bll;
    private readonly ServicoController _controller;

    public ServicoControllerTests()
    {
        _bll = new Mock<IServicoBLL>();
        _controller = new ServicoController(_bll.Object);
    }

    [Fact]
    public async Task Get_ReturnsOk_ComResultadoPaginado()
    {
        var esperado = new PagedResultDTO<ServicoDTO>(new List<ServicoDTO>(), 0, "");
        _bll.Setup(x => x.ObterPaginadoAsync(1, 10, null)).ReturnsAsync(esperado);

        var result = await _controller.Get(1, 10, null);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task GetById_ReturnsOk_ComDto()
    {
        var esperado = new ServicoDTO { Id = 1, Nome = "Corte" };
        _bll.Setup(x => x.ObterPorIdAsync(1)).ReturnsAsync(esperado);

        var result = await _controller.GetById(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task Post_ReturnsOk()
    {
        var dto = new ServicoDTO { Nome = "Barba" };
        _bll.Setup(x => x.CriarAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Post(dto);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Put_ReturnsOk()
    {
        var dto = new ServicoDTO { Nome = "Barba Editada" };
        _bll.Setup(x => x.EditarAsync(1, dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Put(1, dto);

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
