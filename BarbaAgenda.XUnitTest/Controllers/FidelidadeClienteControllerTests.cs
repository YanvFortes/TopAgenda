using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class FidelidadeClienteControllerTests
{
    private readonly Mock<IFidelidadeClienteBLL> _bll;
    private readonly FidelidadeClienteController _controller;

    public FidelidadeClienteControllerTests()
    {
        _bll = new Mock<IFidelidadeClienteBLL>();
        _controller = new FidelidadeClienteController(_bll.Object);
    }

    [Fact]
    public async Task PorCliente_ReturnsOk()
    {
        var esperado = new List<FidelidadeClienteDTO> { new FidelidadeClienteDTO { ClienteId = 1 } };
        _bll.Setup(x => x.ObterPorClienteAsync(1)).ReturnsAsync(esperado);

        var result = await _controller.PorCliente(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task RegistrarServico_QuandoSucesso_ReturnsOk()
    {
        _bll.Setup(x => x.RegistrarServicoAsync(1, 2)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.RegistrarServico(1, 2);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task RegistrarServico_QuandoFalha_ReturnsBadRequest()
    {
        _bll.Setup(x => x.RegistrarServicoAsync(1, 99)).ReturnsAsync(new RetornoDTO<bool>(false, "Serviço não encontrado"));

        var result = await _controller.RegistrarServico(1, 99);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task ConsumirPremio_QuandoSucesso_ReturnsOk()
    {
        _bll.Setup(x => x.ConsumirPremioAsync(1, 2)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.ConsumirPremio(1, 2);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task ConsumirPremio_QuandoFalha_ReturnsBadRequest()
    {
        _bll.Setup(x => x.ConsumirPremioAsync(1, 2)).ReturnsAsync(new RetornoDTO<bool>(false, "Pontos insuficientes"));

        var result = await _controller.ConsumirPremio(1, 2);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }
}
