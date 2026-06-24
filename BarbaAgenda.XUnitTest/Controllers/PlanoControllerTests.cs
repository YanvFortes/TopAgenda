using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class PlanoControllerTests
{
    private readonly Mock<IPlanoBLL> _bll;
    private readonly PlanoController _controller;

    public PlanoControllerTests()
    {
        _bll = new Mock<IPlanoBLL>();
        _controller = new PlanoController(_bll.Object);
    }

    [Fact]
    public async Task Get_ReturnsOk_ComLista()
    {
        var esperado = new List<PlanoDTO> { new PlanoDTO { Id = 1, Nome = "Básico" } };
        _bll.Setup(x => x.ListarAsync()).ReturnsAsync(esperado);

        var result = await _controller.Get();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task GetById_ReturnsOk_ComDto()
    {
        var esperado = new PlanoDTO { Id = 1, Nome = "Básico" };
        _bll.Setup(x => x.ObterAsync(1)).ReturnsAsync(esperado);

        var result = await _controller.GetById(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task Post_ReturnsOk()
    {
        var dto = new PlanoDTO { Nome = "Premium" };
        _bll.Setup(x => x.SalvarAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Post(dto);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Put_ReturnsOk()
    {
        var dto = new PlanoDTO { Id = 1, Nome = "Editado" };
        _bll.Setup(x => x.SalvarAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Put(dto);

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
