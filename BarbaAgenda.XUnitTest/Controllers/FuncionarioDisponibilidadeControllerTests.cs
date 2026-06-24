using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class FuncionarioDisponibilidadeControllerTests
{
    private readonly Mock<IFuncionarioDisponibilidadeBLL> _bll;
    private readonly FuncionarioDisponibilidadeController _controller;

    public FuncionarioDisponibilidadeControllerTests()
    {
        _bll = new Mock<IFuncionarioDisponibilidadeBLL>();
        _controller = new FuncionarioDisponibilidadeController(_bll.Object);
    }

    [Fact]
    public async Task PorFuncionario_ReturnsOk_ComLista()
    {
        var esperado = new List<FuncionarioDisponibilidadeDTO>
        {
            new FuncionarioDisponibilidadeDTO { FuncionarioId = 1 }
        };
        _bll.Setup(x => x.ObterPorFuncionarioAsync(1)).ReturnsAsync(esperado);

        var result = await _controller.PorFuncionario(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task Cadastrar_ReturnsOk()
    {
        var dto = new FuncionarioDisponibilidadeDTO { FuncionarioId = 1 };
        _bll.Setup(x => x.CriarAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Cadastrar(dto);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task SalvarSemana_ReturnsOk()
    {
        var dto = new FuncionarioDisponibilidadeSemanaDTO { FuncionarioId = 1, Dias = new() };
        _bll.Setup(x => x.SalvarSemanaAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.SalvarSemana(dto);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsOk()
    {
        _bll.Setup(x => x.ExcluirAsync(1)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Delete(1);

        Assert.IsType<OkObjectResult>(result.Result);
    }
}
