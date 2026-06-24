using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Services.Interfaces;
using BarbaAgenda.DTO.Cep;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class CepControllerTests
{
    private readonly Mock<ICepService> _cepService;
    private readonly CepController _controller;

    public CepControllerTests()
    {
        _cepService = new Mock<ICepService>();
        _controller = new CepController(_cepService.Object);
    }

    [Fact]
    public async Task Buscar_QuandoCepEncontrado_ReturnsOk()
    {
        var esperado = new CepDTO { Cep = "01310100", Street = "Av. Paulista" };
        _cepService.Setup(x => x.BuscarAsync("01310100")).ReturnsAsync(esperado);

        var result = await _controller.Buscar("01310100");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task Buscar_QuandoCepNaoEncontrado_ReturnsNotFound()
    {
        _cepService.Setup(x => x.BuscarAsync("99999999")).ReturnsAsync((CepDTO?)null);

        var result = await _controller.Buscar("99999999");

        Assert.IsType<NotFoundObjectResult>(result.Result);
    }
}
