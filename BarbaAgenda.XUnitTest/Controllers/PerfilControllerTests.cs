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

public class PerfilControllerTests
{
    private readonly Mock<IPerfilBLL> _bll;
    private readonly PerfilController _controller;

    public PerfilControllerTests()
    {
        _bll = new Mock<IPerfilBLL>();
        _controller = new PerfilController(_bll.Object);
    }

    [Fact]
    public async Task Obter_QuandoEmpresaIdPresente_ReturnsOk()
    {
        _controller.ControllerContext = CriarContextoComClaim("empresaId", "3");
        var perfil = new PerfilDTO { Descricao = "Barbearia top" };
        _bll.Setup(x => x.ObterAsync(3)).ReturnsAsync(perfil);

        var result = await _controller.Obter();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(perfil, ok.Value);
    }

    [Fact]
    public async Task Obter_SemEmpresaId_ReturnsUnauthorized()
    {
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal() }
        };

        var result = await _controller.Obter();

        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public async Task Salvar_QuandoSucesso_ReturnsOk()
    {
        var dto = new PerfilDTO { Descricao = "Nova descrição" };
        _bll.Setup(x => x.SalvarAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Salvar(dto);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Salvar_QuandoFalha_ReturnsBadRequest()
    {
        var dto = new PerfilDTO();
        _bll.Setup(x => x.SalvarAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(false, "Erro ao salvar"));

        var result = await _controller.Salvar(dto);

        Assert.IsType<BadRequestObjectResult>(result);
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
