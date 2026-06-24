using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Dashboard;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class DashboardControllerTests
{
    private readonly Mock<IDashboardBLL> _bll;
    private readonly DashboardController _controller;
    private readonly DateTime _inicio = new DateTime(2025, 1, 1);
    private readonly DateTime _fim = new DateTime(2025, 1, 31);

    public DashboardControllerTests()
    {
        _bll = new Mock<IDashboardBLL>();
        _controller = new DashboardController(_bll.Object);
    }

    [Fact]
    public async Task Resumo_ReturnsOk_ComDto()
    {
        var esperado = new DashboardResumoDTO { ReceitaTotal = 1000m };
        _bll.Setup(x => x.ObterResumoAsync(_inicio, _fim)).ReturnsAsync(esperado);

        var result = await _controller.Resumo(_inicio, _fim);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task ReceitaPorDia_ReturnsOk_ComLista()
    {
        var esperado = new List<ReceitaPorDiaDTO> { new ReceitaPorDiaDTO { Data = _inicio, Receita = 200m } };
        _bll.Setup(x => x.ReceitaPorDiaAsync(_inicio, _fim)).ReturnsAsync(esperado);

        var result = await _controller.ReceitaPorDia(_inicio, _fim);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task ReceitaPorFuncionario_ReturnsOk_ComLista()
    {
        var esperado = new List<ReceitaPorFuncionarioDTO>
        {
            new ReceitaPorFuncionarioDTO { Funcionario = "Carlos", Receita = 500m }
        };
        _bll.Setup(x => x.ReceitaPorFuncionarioAsync(_inicio, _fim)).ReturnsAsync(esperado);

        var result = await _controller.ReceitaPorFuncionario(_inicio, _fim);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task ServicosMaisVendidos_ReturnsOk_ComLista()
    {
        var esperado = new List<ServicoRankingDTO>
        {
            new ServicoRankingDTO { Servico = "Corte", Quantidade = 30 }
        };
        _bll.Setup(x => x.ServicosMaisVendidosAsync(_inicio, _fim)).ReturnsAsync(esperado);

        var result = await _controller.ServicosMaisVendidos(_inicio, _fim);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task StatusResumo_ReturnsOk_ComDto()
    {
        var esperado = new StatusAgendamentoResumoDTO { Finalizados = 10, Cancelados = 2 };
        _bll.Setup(x => x.StatusResumoAsync(_inicio, _fim)).ReturnsAsync(esperado);

        var result = await _controller.StatusResumo(_inicio, _fim);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }
}
