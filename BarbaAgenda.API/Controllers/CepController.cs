using BarbaAgenda.BLL.Services.Interfaces;
using BarbaAgenda.DTO.Cep;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarbaAgenda.API.Controllers;

[ApiController, Route("api/[controller]")]
public class CepController : ControllerBase
{
    private readonly ICepService _cepService;

    public CepController(ICepService viaCepService)
        => _cepService = viaCepService;

#if !DEBUG
    [AllowAnonymous]
#endif
    [HttpGet("{cep}")]
    public async Task<ActionResult<CepDTO>> Buscar(string cep)
    {
        var result = await _cepService.BuscarAsync(cep);

        if (result == null)
            return NotFound("CEP não encontrado.");

        return Ok(result);
    }
}