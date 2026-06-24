using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Utils;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Public;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class AgendamentoControllerTests
{
    private readonly Mock<IAgendamentoBLL> _bll;
    private readonly RateLimiterUtils _rateLimiter;
    private readonly Mock<IHttpContextAccessor> _httpContextAccessor;
    private readonly AgendamentoController _controller;

    public AgendamentoControllerTests()
    {
        _bll = new Mock<IAgendamentoBLL>();
        _httpContextAccessor = new Mock<IHttpContextAccessor>();
        _rateLimiter = new RateLimiterUtils(new MemoryCache(new MemoryCacheOptions()));
        _controller = new AgendamentoController(_bll.Object, _rateLimiter, _httpContextAccessor.Object);
    }

    [Fact]
    public async Task Get_ReturnsOk_ComResultadoPaginado()
    {
        var esperado = new PagedResultDTO<AgendamentoDTO>(new List<AgendamentoDTO>(), 0, "");
        _bll.Setup(x => x.ObterPaginadoAsync(1, 10, null)).ReturnsAsync(esperado);

        var result = await _controller.Get(1, 10, null);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task GetById_ReturnsOk_ComDto()
    {
        var esperado = new AgendamentoDTO { Id = 1 };
        _bll.Setup(x => x.ObterPorIdAsync(1)).ReturnsAsync(esperado);

        var result = await _controller.GetById(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task AgendaPeriodo_ReturnsOk_ComLista()
    {
        var inicio = DateTime.Today;
        var fim = DateTime.Today.AddDays(7);
        var esperado = new List<AgendamentoDTO> { new AgendamentoDTO { Id = 1 } };
        _bll.Setup(x => x.ObterAgendaPeriodoAsync(inicio, fim, null, null)).ReturnsAsync(esperado);

        var result = await _controller.AgendaPeriodo(inicio, fim, null, null);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task HorariosDisponiveis_ReturnsOk_ComLista()
    {
        var esperado = new List<DateTime> { DateTime.Today.AddHours(9) };
        _bll.Setup(x => x.ObterHorariosDisponiveisPublicoAsync("slug", 1, 1, It.IsAny<DateTime>()))
            .ReturnsAsync(esperado);

        var result = await _controller.Horarios("slug", 1, 1, DateTime.Today);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task ObterPublico_QuandoEncontrado_ReturnsOk()
    {
        var esperado = new EmpresaPublicoDTO { Slug = "barbearia" };
        _bll.Setup(x => x.ObterDadosPublicosAsync("barbearia")).ReturnsAsync(esperado);

        var result = await _controller.ObterPublico("barbearia");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(esperado, ok.Value);
    }

    [Fact]
    public async Task ObterPublico_QuandoNaoEncontrado_ReturnsNotFound()
    {
        _bll.Setup(x => x.ObterDadosPublicosAsync("inexistente")).ReturnsAsync((EmpresaPublicoDTO?)null);

        var result = await _controller.ObterPublico("inexistente");

        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task CriarPublico_QuandoIpNulo_ReturnsBadRequest()
    {
        _httpContextAccessor.Setup(x => x.HttpContext).Returns((HttpContext?)null);

        var result = await _controller.CriarPublico(new DTO.Public.AgendamentoPublicoDTO());

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task CriarPublico_QuandoBllFalha_ReturnsBadRequest()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Connection.RemoteIpAddress = System.Net.IPAddress.Loopback;
        _httpContextAccessor.Setup(x => x.HttpContext).Returns(httpContext);
        _bll.Setup(x => x.CriarPublicoAsync(It.IsAny<DTO.Public.AgendamentoPublicoDTO>()))
            .ReturnsAsync(new RetornoDTO<bool>(false, "Erro"));

        var result = await _controller.CriarPublico(new DTO.Public.AgendamentoPublicoDTO());

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task CriarPublico_QuandoSucesso_ReturnsOk()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Connection.RemoteIpAddress = System.Net.IPAddress.Loopback;
        _httpContextAccessor.Setup(x => x.HttpContext).Returns(httpContext);
        _bll.Setup(x => x.CriarPublicoAsync(It.IsAny<DTO.Public.AgendamentoPublicoDTO>()))
            .ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.CriarPublico(new DTO.Public.AgendamentoPublicoDTO());

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Post_QuandoSucesso_ReturnsOk()
    {
        var dto = new AgendamentoDTO();
        _bll.Setup(x => x.CriarAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Post(dto);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Post_QuandoBllFalha_ReturnsBadRequest()
    {
        var dto = new AgendamentoDTO();
        _bll.Setup(x => x.CriarAsync(dto)).ReturnsAsync(new RetornoDTO<bool>(false, "Erro"));

        var result = await _controller.Post(dto);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Put_QuandoSucesso_ReturnsOk()
    {
        var dto = new AgendamentoDTO();
        _bll.Setup(x => x.EditarAsync(1, dto)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Put(1, dto);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Put_QuandoBllFalha_ReturnsBadRequest()
    {
        var dto = new AgendamentoDTO();
        _bll.Setup(x => x.EditarAsync(1, dto)).ReturnsAsync(new RetornoDTO<bool>(false, "Erro"));

        var result = await _controller.Put(1, dto);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Delete_ReturnsOk()
    {
        _bll.Setup(x => x.ExcluirAsync(1)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Delete(1);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Confirmar_ReturnsOk()
    {
        _bll.Setup(x => x.ConfirmarAsync(1)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Confirmar(1);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Cancelar_ReturnsOk()
    {
        _bll.Setup(x => x.CancelarAsync(1)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Cancelar(1);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Finalizar_ReturnsOk()
    {
        _bll.Setup(x => x.FinalizarAsync(1)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Finalizar(1);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task MarcarNaoCompareceu_ReturnsOk()
    {
        _bll.Setup(x => x.MarcarNaoCompareceuAsync(1)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.MarcarNaoCompareceu(1);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Reagendar_ReturnsOk()
    {
        var inicio = DateTime.Today.AddHours(10);
        var fim = DateTime.Today.AddHours(11);
        _bll.Setup(x => x.ReagendarAsync(1, inicio, fim)).ReturnsAsync(new RetornoDTO<bool>(true));

        var result = await _controller.Reagendar(1, inicio, fim);

        Assert.IsType<OkObjectResult>(result.Result);
    }
}
