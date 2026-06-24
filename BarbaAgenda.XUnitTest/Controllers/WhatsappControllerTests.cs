using Xunit;
using BarbaAgenda.API.Controllers;
using BarbaAgenda.BLL.Services.Interfaces;
using BarbaAgenda.DTO.Whatsapp.Message;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BarbaAgenda.XUnitTest.Controllers;

public class WhatsappControllerTests
{
    private readonly Mock<IWhatsappService> _service;
    private readonly WhatsappController _controller;

    public WhatsappControllerTests()
    {
        _service = new Mock<IWhatsappService>();
        _controller = new WhatsappController(_service.Object);
    }

    [Fact]
    public async Task EnviarTemplate_ReturnsOk_ComMensagemEnviada()
    {
        var dto = new SendTemplateRequestDTO { To = "5511999999999" };
        _service.Setup(x => x.EnviarTemplateAsync(dto)).Returns(Task.CompletedTask);

        var result = await _controller.EnviarTemplate(dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Mensagem enviada.", ok.Value);
    }

    [Fact]
    public async Task EnviarTemplate_ChamaBllUmaVez()
    {
        var dto = new SendTemplateRequestDTO { To = "5511999999999" };
        _service.Setup(x => x.EnviarTemplateAsync(dto)).Returns(Task.CompletedTask);

        await _controller.EnviarTemplate(dto);

        _service.Verify(x => x.EnviarTemplateAsync(dto), Times.Once);
    }
}
