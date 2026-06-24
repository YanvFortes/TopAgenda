using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Requests;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class UsuariosControllerTests
{
    private readonly Mock<IUsuarioBLL> _bll;
    private readonly UsuariosController _controller;

    public UsuariosControllerTests()
    {
        _bll = new Mock<IUsuarioBLL>();
        _controller = new UsuariosController(_bll.Object);
    }

    [Fact]
    public async Task Listar_ReturnsOk_ComResultadoPaginado()
    {
        var esperado = new PagedResultDTO<UsuarioDTO>(new List<UsuarioDTO>(), 0, "");
        _bll.Setup(x => x.ObterPaginadoAsync(1, 10, null)).ReturnsAsync(esperado);

        var result = await _controller.Listar(1, 10, null);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task Obter_ReturnsOk_ComDto()
    {
        var esperado = new UsuarioDTO { Id = 1, Email = "user@email.com" };
        _bll.Setup(x => x.ObterPorIdAsync(1)).ReturnsAsync(esperado);

        var result = await _controller.Obter(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task Cadastrar_ReturnsOk()
    {
        var dto = new UsuarioCriarRequestDTO { Email = "novo@email.com" };
        _bll.Setup(x => x.CriarAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Cadastrar(dto);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Editar_AtribuiIdEReturnsOk()
    {
        var dto = new UsuarioEditarRequestDTO { Email = "edit@email.com" };
        _bll.Setup(x => x.AtualizarAsync(It.Is<UsuarioEditarRequestDTO>(d => d.Id == 5)))
            .ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Editar(5, dto);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(5, dto.Id);
    }

    [Fact]
    public async Task Delete_ReturnsOk()
    {
        _bll.Setup(x => x.ExcluirAsync(5)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Delete(5);

        Assert.IsType<OkObjectResult>(result.Result);
    }
}
