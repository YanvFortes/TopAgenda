using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Requests;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class PagamentoControllerTests
{
    private readonly Mock<IPagamentoBLL> _bll;
    private readonly PagamentoController _controller;

    public PagamentoControllerTests()
    {
        _bll = new Mock<IPagamentoBLL>();
        _controller = new PagamentoController(_bll.Object);
    }

    [Fact]
    public async Task AssinarPlano_QuandoSucesso_ReturnsOk()
    {
        var request = new CriarAssinaturaRequestDTO { PlanoId = 1 };
        _bll.Setup(x => x.CriarAssinaturaPlanoAsync(1, request.Cartao))
            .ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.AssinarPlano(request);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task AssinarPlano_QuandoFalha_ReturnsBadRequest()
    {
        var request = new CriarAssinaturaRequestDTO { PlanoId = 1 };
        _bll.Setup(x => x.CriarAssinaturaPlanoAsync(1, request.Cartao))
            .ReturnsAsync(new RetornoDTO<bool>(false, "Cartão inválido"));

        var result = await _controller.AssinarPlano(request);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task TrocarPlano_QuandoSucesso_ReturnsOk()
    {
        _bll.Setup(x => x.AtualizarPlanoAsync(2)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.TrocarPlano(2);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task TrocarPlano_QuandoFalha_ReturnsBadRequest()
    {
        _bll.Setup(x => x.AtualizarPlanoAsync(99)).ReturnsAsync(new RetornoDTO<bool>(false, "Plano não encontrado"));

        var result = await _controller.TrocarPlano(99);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task AtualizarCartao_QuandoSucesso_ReturnsOk()
    {
        var cartao = new DTO.Utils.CartaoDTO { Numero = "4111111111111111" };
        _bll.Setup(x => x.AtualizarCartaoAsync(cartao)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.AtualizarCartao(cartao);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task AtualizarCartao_QuandoFalha_ReturnsBadRequest()
    {
        var cartao = new DTO.Utils.CartaoDTO { Numero = "0000" };
        _bll.Setup(x => x.AtualizarCartaoAsync(cartao)).ReturnsAsync(new RetornoDTO<bool>(false, "Cartão inválido"));

        var result = await _controller.AtualizarCartao(cartao);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }
}
