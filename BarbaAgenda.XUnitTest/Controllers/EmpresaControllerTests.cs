using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;

namespace BarbaAgenda.XUnitTest.Controllers;

public class EmpresaControllerTests
{
    private readonly Mock<IEmpresaBLL> _bll;
    private readonly EmpresaController _controller;

    public EmpresaControllerTests()
    {
        _bll = new Mock<IEmpresaBLL>();
        _controller = new EmpresaController(_bll.Object);
    }

    [Fact]
    public async Task ObterEmpresa_QuandoEmpresaIdPresente_ReturnsOk()
    {
        _controller.ControllerContext = CriarContextoComClaim("empresaId", "5");
        var empresa = new EmpresaDTO { Id = 5, Nome = "Barbearia" };
        _bll.Setup(x => x.ObterPorIdAsync(5)).ReturnsAsync(empresa);

        var result = await _controller.Obter();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(empresa, ok.Value);
    }

    [Fact]
    public async Task ObterEmpresa_SemEmpresaId_ReturnsUnauthorized()
    {
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal() }
        };

        var result = await _controller.Obter();

        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public async Task Get_ReturnsOk_ComResultadoPaginado()
    {
        var esperado = new PagedResultDTO<EmpresaDTO>(new List<EmpresaDTO>(), 0, "");
        _bll.Setup(x => x.ObterPaginadoAsync(1, 10, null)).ReturnsAsync(esperado);

        var result = await _controller.Get(1, 10, null);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task Editar_QuandoSucesso_ReturnsOk()
    {
        var dto = new EmpresaDTO { Nome = "Nova Barbearia" };
        _bll.Setup(x => x.AtualizarAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Editar(dto);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Editar_QuandoFalha_ReturnsBadRequest()
    {
        var dto = new EmpresaDTO { Nome = "" };
        _bll.Setup(x => x.AtualizarAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(false, "Nome inválido"));

        var result = await _controller.Editar(dto);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    private static ControllerContext CriarContextoComClaim(string tipo, string valor) =>
        new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(
                    new ClaimsIdentity(new[] { new Claim(tipo, valor) }))
            }
        };
}
