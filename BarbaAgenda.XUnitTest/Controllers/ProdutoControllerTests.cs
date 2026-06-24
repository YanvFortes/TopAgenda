using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class ProdutoControllerTests
{
    private readonly Mock<IProdutoBLL> _bll;
    private readonly ProdutoController _controller;

    public ProdutoControllerTests()
    {
        _bll = new Mock<IProdutoBLL>();
        _controller = new ProdutoController(_bll.Object);
    }

    [Fact]
    public async Task Get_ReturnsOk_ComResultadoPaginado()
    {
        var esperado = new PagedResultDTO<ProdutoDTO>(new List<ProdutoDTO>(), 0, "");
        _bll.Setup(x => x.ObterPaginadoAsync(1, 10, null)).ReturnsAsync(esperado);

        var result = await _controller.Get(1, 10, null);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task GetById_ReturnsOk_ComDto()
    {
        var esperado = new ProdutoDTO { Id = 3, Nome = "Pomada" };
        _bll.Setup(x => x.ObterPorIdAsync(3)).ReturnsAsync(esperado);

        var result = await _controller.GetById(3);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task Post_ReturnsOk()
    {
        var dto = new ProdutoDTO { Nome = "Pomada" };
        _bll.Setup(x => x.CriarAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Post(dto);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Put_ReturnsOk()
    {
        var dto = new ProdutoDTO { Nome = "Pomada Editada" };
        _bll.Setup(x => x.EditarAsync(3, dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Put(3, dto);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Delete_ReturnsOk()
    {
        _bll.Setup(x => x.ExcluirAsync(3)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Delete(3);

        Assert.IsType<OkObjectResult>(result.Result);
    }
}
