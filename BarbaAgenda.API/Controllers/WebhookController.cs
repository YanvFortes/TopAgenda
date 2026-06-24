using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DTO.Asaas;
using BarbaAgenda.DTO.Asaas.Webhook;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarbaAgenda.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WebhookController : ControllerBase
{
    private readonly IWebhookBLL _bll;
    private readonly IServiceScopeFactory _scopeFactory;

    public WebhookController(
        IWebhookBLL bll,
        IServiceScopeFactory scopeFactory)
    {
        _bll = bll;
        _scopeFactory = scopeFactory;
    }

    [AllowAnonymous]
    [HttpPost("Asaas")]
    public IActionResult ReceberWebhookAsaas([FromBody] AsaasWebhookDTO entrada)
    {
        _ = Task.Run(async () =>
        {
            using var scope = _scopeFactory.CreateScope();
            var bll = scope.ServiceProvider.GetRequiredService<IWebhookBLL>();
            await bll.ProcessarWebhookAsaasAsync(entrada);
        });

        return Ok(new { received = true });
    }
}