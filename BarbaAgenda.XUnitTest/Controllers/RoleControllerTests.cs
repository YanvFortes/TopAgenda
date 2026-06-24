using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class RoleControllerTests
{
    private readonly Mock<IRoleBLL> _bll;
    private readonly RoleController _controller;

    public RoleControllerTests()
    {
        _bll = new Mock<IRoleBLL>();
        _controller = new RoleController(_bll.Object);
    }

    [Fact]
    public async Task Get_ReturnsOk_ComResultadoPaginado()
    {
        var esperado = new PagedResultDTO<RoleDTO>(new List<RoleDTO>(), 0, "");
        _bll.Setup(x => x.ObterPaginadoAsync(1, 10, null)).ReturnsAsync(esperado);

        var result = await _controller.Get(1, 10, null);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task GetById_ReturnsOk_ComDto()
    {
        var esperado = new RoleDTO { Id = "admin", Name = "Administrador" };
        _bll.Setup(x => x.ObterPorIdAsync("admin")).ReturnsAsync(esperado);

        var result = await _controller.GetById("admin");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task Post_ReturnsOk()
    {
        var dto = new RoleDTO { Name = "gerente" };
        _bll.Setup(x => x.CriarAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Post(dto);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Put_AtribuiIdEReturnsOk()
    {
        var dto = new RoleDTO { Name = "gerente" };
        _bll.Setup(x => x.AtualizarAsync(It.Is<RoleDTO>(r => r.Id == "role-1")))
            .ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Put("role-1", dto);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal("role-1", dto.Id);
    }

    [Fact]
    public async Task Delete_ReturnsOk()
    {
        _bll.Setup(x => x.ExcluirAsync("role-1")).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Delete("role-1");

        Assert.IsType<OkObjectResult>(result.Result);
    }
}
