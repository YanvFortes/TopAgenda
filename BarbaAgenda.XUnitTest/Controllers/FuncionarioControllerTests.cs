using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class FuncionarioControllerTests
{
    private readonly Mock<IFuncionarioBLL> _bll;
    private readonly FuncionarioController _controller;

    public FuncionarioControllerTests()
    {
        _bll = new Mock<IFuncionarioBLL>();
        _controller = new FuncionarioController(_bll.Object);
    }

    [Fact]
    public async Task Get_ReturnsOk_ComResultadoPaginado()
    {
        var esperado = new PagedResultDTO<FuncionarioDTO>(new List<FuncionarioDTO>(), 0, "");
        _bll.Setup(x => x.ObterPaginadoAsync(1, 10, null)).ReturnsAsync(esperado);

        var result = await _controller.Get(1, 10, null);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task GetById_ReturnsOk_ComDto()
    {
        var esperado = new FuncionarioDTO { Id = 2, Nome = "Carlos" };
        _bll.Setup(x => x.ObterPorIdAsync(2)).ReturnsAsync(esperado);

        var result = await _controller.GetById(2);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task Ativos_ReturnsOk_ComLista()
    {
        var esperado = new List<FuncionarioDTO> { new FuncionarioDTO { Id = 1, Nome = "Ativo" } };
        _bll.Setup(x => x.ObterAtivosAsync()).ReturnsAsync(esperado);

        var result = await _controller.Ativos();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task Post_QuandoSucesso_ReturnsOk()
    {
        var dto = new FuncionarioDTO { Nome = "Novo" };
        _bll.Setup(x => x.CriarAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Post(dto);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Post_QuandoFalha_ReturnsBadRequest()
    {
        var dto = new FuncionarioDTO();
        _bll.Setup(x => x.CriarAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(false, "Erro"));

        var result = await _controller.Post(dto);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Put_QuandoSucesso_ReturnsOk()
    {
        var dto = new FuncionarioDTO { Nome = "Editado" };
        _bll.Setup(x => x.EditarAsync(2, dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Put(2, dto);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Put_QuandoFalha_ReturnsBadRequest()
    {
        var dto = new FuncionarioDTO();
        _bll.Setup(x => x.EditarAsync(2, dto)).ReturnsAsync(new RetornoDTO<bool>(false, "Não encontrado"));

        var result = await _controller.Put(2, dto);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Delete_QuandoSucesso_ReturnsOk()
    {
        _bll.Setup(x => x.ExcluirAsync(2)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Delete(2);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Delete_QuandoFalha_ReturnsBadRequest()
    {
        _bll.Setup(x => x.ExcluirAsync(99)).ReturnsAsync(new RetornoDTO<bool>(false, "Não encontrado"));

        var result = await _controller.Delete(99);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Ativar_ReturnsOk()
    {
        _bll.Setup(x => x.AtivarAsync(2)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Ativar(2);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Desativar_ReturnsOk()
    {
        _bll.Setup(x => x.DesativarAsync(2)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Desativar(2);

        Assert.IsType<OkObjectResult>(result.Result);
    }
}
