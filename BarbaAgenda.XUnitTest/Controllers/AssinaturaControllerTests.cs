using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DTO.Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class AssinaturaControllerTests
{
    private readonly Mock<IAssinaturaBLL> _bll;
    private readonly Mock<IUsuarioContexto> _contexto;
    private readonly AssinaturaController _controller;

    public AssinaturaControllerTests()
    {
        _bll = new Mock<IAssinaturaBLL>();
        _contexto = new Mock<IUsuarioContexto>();
        _controller = new AssinaturaController(_bll.Object, _contexto.Object);
    }

    [Fact]
    public async Task Get_QuandoEmpresaValida_ReturnsOk()
    {
        _contexto.Setup(x => x.ObterEmpresaId()).Returns(1);
        var assinatura = new AssinaturaDTO { Id = 10 };
        _bll.Setup(x => x.ObterPorEmpresaAsync(1)).ReturnsAsync(assinatura);

        var result = await _controller.Get();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(assinatura, ok.Value);
    }

    [Fact]
    public async Task Get_QuandoEmpresaNula_ReturnsBadRequest()
    {
        _contexto.Setup(x => x.ObterEmpresaId()).Returns((int?)null);

        var result = await _controller.Get();

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Status_QuandoEmpresaValida_ReturnsOk()
    {
        _contexto.Setup(x => x.ObterEmpresaId()).Returns(1);
        _bll.Setup(x => x.AssinaturaAtivaAsync(1)).ReturnsAsync(true);

        var result = await _controller.Status();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(true, ok.Value);
    }

    [Fact]
    public async Task Status_QuandoEmpresaNula_ReturnsBadRequest()
    {
        _contexto.Setup(x => x.ObterEmpresaId()).Returns((int?)null);

        var result = await _controller.Status();

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task TrocarPlano_QuandoEmpresaValida_ReturnsOk()
    {
        _contexto.Setup(x => x.ObterEmpresaId()).Returns(1);
        _bll.Setup(x => x.TrocarPlanoAsync(1, 2)).ReturnsAsync(true);

        var result = await _controller.TrocarPlano(2);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(true, ok.Value);
    }

    [Fact]
    public async Task TrocarPlano_QuandoEmpresaNula_ReturnsBadRequest()
    {
        _contexto.Setup(x => x.ObterEmpresaId()).Returns((int?)null);

        var result = await _controller.TrocarPlano(2);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task VerificarTrial_QuandoEmpresaValida_ReturnsOk()
    {
        _contexto.Setup(x => x.ObterEmpresaId()).Returns(1);
        _bll.Setup(x => x.ObterDiasRestantesTrialAsync(1)).ReturnsAsync(7);

        var result = await _controller.VerificarTrial();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(7, ok.Value);
    }

    [Fact]
    public async Task VerificarTrial_QuandoEmpresaNula_ReturnsBadRequest()
    {
        _contexto.Setup(x => x.ObterEmpresaId()).Returns((int?)null);

        var result = await _controller.VerificarTrial();

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }
}
