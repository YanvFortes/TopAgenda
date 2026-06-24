using BarbaAgenda.BLL.Services.Interfaces;
using BarbaAgenda.DTO.Whatsapp.Message;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarbaAgenda.API.Controllers;

[ApiController, Route("api/[controller]")]
public class WhatsappController : ControllerBase
{
    private readonly IWhatsappService _whatsappService;

    public WhatsappController(IWhatsappService whatsappService)
        => _whatsappService = whatsappService;

    [AllowAnonymous]
    [HttpPost("EnviarTemplate")]
    public async Task<ActionResult> EnviarTemplate(SendTemplateRequestDTO dto)
    {
        await _whatsappService.EnviarTemplateAsync(dto);
        return Ok("Mensagem enviada.");
    }
}
