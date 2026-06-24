using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class RelatorioControllerTests
{
    private readonly Mock<IRelatorioBLL> _bll;
    private readonly RelatorioController _controller;
    private readonly DateTime _inicio = new DateTime(2025, 1, 1);
    private readonly DateTime _fim = new DateTime(2025, 1, 31);

    public RelatorioControllerTests()
    {
        _bll = new Mock<IRelatorioBLL>();
        _controller = new RelatorioController(_bll.Object);
    }

    [Fact]
    public async Task Faturamento_QuandoDatasValidas_ReturnsFile()
    {
        var pdf = new byte[] { 0x25, 0x50, 0x44, 0x46 };
        _bll.Setup(x => x.GerarRelatorioFaturamentoAsync(_inicio, _fim)).ReturnsAsync(pdf);

        var result = await _controller.RelatorioFaturamento(_inicio, _fim);

        Assert.IsType<FileContentResult>(result);
    }

    [Fact]
    public async Task Faturamento_QuandoInicioMaiorQueFim_ReturnsBadRequest()
    {
        var result = await _controller.RelatorioFaturamento(_fim, _inicio);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Comissoes_QuandoDatasValidas_ReturnsFile()
    {
        var pdf = new byte[] { 0x25, 0x50, 0x44, 0x46 };
        _bll.Setup(x => x.GerarRelatorioComissoesAsync(_inicio, _fim)).ReturnsAsync(pdf);

        var result = await _controller.RelatorioComissoes(_inicio, _fim);

        Assert.IsType<FileContentResult>(result);
    }

    [Fact]
    public async Task Comissoes_QuandoInicioMaiorQueFim_ReturnsBadRequest()
    {
        var result = await _controller.RelatorioComissoes(_fim, _inicio);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Agendamentos_QuandoDatasValidas_ReturnsFile()
    {
        var pdf = new byte[] { 0x25, 0x50, 0x44, 0x46 };
        _bll.Setup(x => x.GerarRelatorioAgendamentosAsync(_inicio, _fim)).ReturnsAsync(pdf);

        var result = await _controller.RelatorioAgendamentos(_inicio, _fim);

        Assert.IsType<FileContentResult>(result);
    }

    [Fact]
    public async Task Agendamentos_QuandoInicioMaiorQueFim_ReturnsBadRequest()
    {
        var result = await _controller.RelatorioAgendamentos(_fim, _inicio);

        Assert.IsType<BadRequestObjectResult>(result);
    }
}
