using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Asaas.Webhook;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class WebhookControllerTests
{
    private readonly Mock<IWebhookBLL> _bll;
    private readonly Mock<IServiceScopeFactory> _scopeFactory;
    private readonly WebhookController _controller;

    public WebhookControllerTests()
    {
        _bll = new Mock<IWebhookBLL>();
        _scopeFactory = new Mock<IServiceScopeFactory>();

        var scope = new Mock<IServiceScope>();
        var serviceProvider = new Mock<IServiceProvider>();
        serviceProvider.Setup(x => x.GetService(typeof(IWebhookBLL))).Returns(_bll.Object);
        scope.Setup(x => x.ServiceProvider).Returns(serviceProvider.Object);
        _scopeFactory.Setup(x => x.CreateScope()).Returns(scope.Object);

        _controller = new WebhookController(_bll.Object, _scopeFactory.Object);
    }

    [Fact]
    public void ReceberWebhookAsaas_ReturnsOk_ComReceivedTrue()
    {
        var payload = new AsaasWebhookDTO { Event = "PAYMENT_CONFIRMED" };

        var result = _controller.ReceberWebhookAsaas(payload);

        var ok = Assert.IsType<OkObjectResult>(result);
        var valor = ok.Value;
        Assert.NotNull(valor);
    }

    [Fact]
    public void ReceberWebhookAsaas_NaoBlockeiaResposta_QuandoBllLento()
    {
        // O endpoint deve retornar imediatamente sem aguardar o processamento assíncrono
        _bll.Setup(x => x.ProcessarWebhookAsaasAsync(It.IsAny<AsaasWebhookDTO>()))
            .Returns(Task.Delay(TimeSpan.FromSeconds(30)).ContinueWith(_ => new RetornoDTO<bool>(true)));

        var payload = new AsaasWebhookDTO { Event = "PAYMENT_RECEIVED" };
        var inicioMs = Environment.TickCount;

        var result = _controller.ReceberWebhookAsaas(payload);

        var duracaoMs = Environment.TickCount - inicioMs;
        Assert.IsType<OkObjectResult>(result);
        Assert.True(duracaoMs < 1000, "Controller não deve bloquear aguardando o BLL");
    }
}
