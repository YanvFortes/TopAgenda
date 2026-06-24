using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class FuncionarioServicoControllerTests
{
    private readonly Mock<IFuncionarioServicoBLL> _bll;
    private readonly FuncionarioServicoController _controller;

    public FuncionarioServicoControllerTests()
    {
        _bll = new Mock<IFuncionarioServicoBLL>();
        _controller = new FuncionarioServicoController(_bll.Object);
    }

    [Fact]
    public async Task PorFuncionario_ReturnsOk_ComLista()
    {
        var esperado = new List<FuncionarioServicoDTO> { new FuncionarioServicoDTO { FuncionarioId = 1 } };
        _bll.Setup(x => x.ObterPorFuncionarioAsync(1)).ReturnsAsync(esperado);

        var result = await _controller.PorFuncionario(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task Configuracao_ReturnsOk_ComLista()
    {
        var esperado = new List<FuncionarioServicoConfigDTO>
        {
            new FuncionarioServicoConfigDTO { ServicoNome = "Corte", Vinculado = true }
        };
        _bll.Setup(x => x.ObterConfiguracaoAsync(1)).ReturnsAsync(esperado);

        var result = await _controller.Configuracao(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task Vincular_ReturnsOk()
    {
        var dto = new FuncionarioServicoDTO { FuncionarioId = 1, ServicoId = 2 };
        _bll.Setup(x => x.VincularServicoAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Vincular(dto);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Editar_ReturnsOk()
    {
        var dto = new FuncionarioServicoDTO { FuncionarioId = 1, ServicoId = 2, PercentualComissao = 10m };
        _bll.Setup(x => x.AtualizarServicoAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Editar(dto);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Remover_ReturnsOk()
    {
        _bll.Setup(x => x.RemoverServicoAsync(1, 2)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Remover(1, 2);

        Assert.IsType<OkObjectResult>(result.Result);
    }
}
