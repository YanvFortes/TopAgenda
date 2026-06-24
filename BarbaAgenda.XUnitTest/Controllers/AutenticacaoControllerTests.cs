using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Requests;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;

namespace BarbaAgenda.XUnitTest.Controllers;

public class AutenticacaoControllerTests
{
    private readonly Mock<IAutenticacaoBLL> _bll;
    private readonly AutenticacaoController _controller;

    public AutenticacaoControllerTests()
    {
        _bll = new Mock<IAutenticacaoBLL>();
        _controller = new AutenticacaoController(_bll.Object);
    }

    [Fact]
    public async Task Login_QuandoMensagemOk_ReturnsOk()
    {
        var dto = new AutenticacaoDTO { Usuario = "user", Senha = "pass" };
        _bll.Setup(x => x.Login(dto)).ReturnsAsync(new RetornoDTO<string>("token"));

        var result = await _controller.Login(dto);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Login_QuandoMensagemDiferenteDeOk_ReturnsUnauthorized()
    {
        var dto = new AutenticacaoDTO { Usuario = "user", Senha = "errada" };
        _bll.Setup(x => x.Login(dto)).ReturnsAsync(new RetornoDTO<string>("", "Credenciais inválidas"));

        var result = await _controller.Login(dto);

        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public async Task Register_QuandoSucesso_ReturnsOk()
    {
        var dto = new RegisterRequestDTO { Email = "novo@email.com" };
        _bll.Setup(x => x.RegisterAsync(dto)).ReturnsAsync(new RetornoDTO<string>("token"));

        var result = await _controller.Register(dto);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Register_QuandoFalha_ReturnsBadRequest()
    {
        var dto = new RegisterRequestDTO { Email = "existente@email.com" };
        _bll.Setup(x => x.RegisterAsync(dto)).ReturnsAsync(new RetornoDTO<string>("", "Email já cadastrado"));

        var result = await _controller.Register(dto);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task EsqueciSenha_QuandoSucesso_ReturnsOk()
    {
        _bll.Setup(x => x.EsqueciSenhaAsync("email@email.com"))
            .ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.EsqueciSenha("email@email.com");

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task EsqueciSenha_QuandoFalha_ReturnsBadRequest()
    {
        _bll.Setup(x => x.EsqueciSenhaAsync("naocadastrado@email.com"))
            .ReturnsAsync(new RetornoDTO<bool>(false, "Email não encontrado"));

        var result = await _controller.EsqueciSenha("naocadastrado@email.com");

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task ResetarSenha_QuandoSucesso_ReturnsOk()
    {
        var dto = new ResetSenhaRequestDTO { Email = "e@e.com", Token = "tok", NovaSenha = "nova" };
        _bll.Setup(x => x.ResetarSenhaAsync(dto.Email, dto.Token, dto.NovaSenha))
            .ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.ResetarSenha(dto);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task ResetarSenha_QuandoFalha_ReturnsBadRequest()
    {
        var dto = new ResetSenhaRequestDTO { Email = "e@e.com", Token = "invalido", NovaSenha = "nova" };
        _bll.Setup(x => x.ResetarSenhaAsync(dto.Email, dto.Token, dto.NovaSenha))
            .ReturnsAsync(new RetornoDTO<bool>(false, "Token inválido"));

        var result = await _controller.ResetarSenha(dto);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task TrocarSenha_QuandoUserIdPresente_ESuccesso_ReturnsOk()
    {
        const string userId = "user-123";
        _controller.ControllerContext = CriarContextoComClaim(ClaimTypes.NameIdentifier, userId);
        var dto = new TrocarSenhaRequestDTO { SenhaAtual = "antiga", NovaSenha = "nova" };
        _bll.Setup(x => x.TrocarSenhaAsync(userId, dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.TrocarSenha(dto);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task TrocarSenha_QuandoUserIdPresente_EFalha_ReturnsBadRequest()
    {
        const string userId = "user-123";
        _controller.ControllerContext = CriarContextoComClaim(ClaimTypes.NameIdentifier, userId);
        var dto = new TrocarSenhaRequestDTO { SenhaAtual = "errada", NovaSenha = "nova" };
        _bll.Setup(x => x.TrocarSenhaAsync(userId, dto))
            .ReturnsAsync(new RetornoDTO<bool>(false, "Senha incorreta"));

        var result = await _controller.TrocarSenha(dto);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task TrocarSenha_SemUserId_ReturnsUnauthorized()
    {
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal() }
        };

        var result = await _controller.TrocarSenha(new TrocarSenhaRequestDTO());

        Assert.IsType<UnauthorizedResult>(result);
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
