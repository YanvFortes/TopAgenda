using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class ClienteControllerTests
{
    private readonly Mock<IClienteBLL> _bll;
    private readonly ClienteController _controller;

    public ClienteControllerTests()
    {
        _bll = new Mock<IClienteBLL>();
        _controller = new ClienteController(_bll.Object);
    }

    [Fact]
    public async Task Get_ReturnsOk_ComResultadoPaginado()
    {
        var esperado = new PagedResultDTO<ClienteDTO>(new List<ClienteDTO>(), 0, "");
        _bll.Setup(x => x.ObterPaginadoAsync(1, 10, null)).ReturnsAsync(esperado);

        var result = await _controller.Get(1, 10, null);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task GetById_ReturnsOk_ComDto()
    {
        var esperado = new ClienteDTO { Id = 5, Nome = "João" };
        _bll.Setup(x => x.ObterPorIdAsync(5)).ReturnsAsync(esperado);

        var result = await _controller.GetById(5);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task Post_ReturnsOk()
    {
        var dto = new ClienteDTO { Nome = "Maria" };
        _bll.Setup(x => x.CriarAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Post(dto);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Put_ReturnsOk()
    {
        var dto = new ClienteDTO { Nome = "Maria Editada" };
        _bll.Setup(x => x.EditarAsync(5, dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Put(5, dto);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Delete_ReturnsOk()
    {
        _bll.Setup(x => x.ExcluirAsync(5)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Delete(5);

        Assert.IsType<OkObjectResult>(result.Result);
    }
}
