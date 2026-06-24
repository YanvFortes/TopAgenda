using BarbaAgenda.BLL.Entities;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Utils;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Public;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarbaAgenda.API.Controllers;

[ApiController, Route("api/[controller]")]
public class AgendamentoController : ControllerBase
{
    private readonly IAgendamentoBLL _bll;
    private readonly RateLimiterUtils _rateLimiter;
    private readonly IHttpContextAccessor _httpContext;

    public AgendamentoController(
        IAgendamentoBLL bll,
        RateLimiterUtils rateLimiter,
        IHttpContextAccessor httpContext)
    {
        _bll = bll;
        _rateLimiter = rateLimiter;
        _httpContext = httpContext;
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("Get")]
    public async Task<ActionResult<PagedResultDTO<AgendamentoDTO>>> Get(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
        => Ok(await _bll.ObterPaginadoAsync(page, pageSize, search));

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("GetById/{id:int}")]
    public async Task<ActionResult<AgendamentoDTO?>> GetById(int id)
        => Ok(await _bll.ObterPorIdAsync(id));

#if !DEBUG
    [Authorize]
#endif
    [HttpGet("AgendaPeriodo")]
    public async Task<ActionResult<List<AgendamentoDTO>>> AgendaPeriodo(
        [FromQuery] DateTime dataInicio,
        [FromQuery] DateTime dataFim,
        [FromQuery] int? funcionarioId = null,
        [FromQuery] int? servicoId = null)
        => Ok(await _bll.ObterAgendaPeriodoAsync(
            dataInicio,
            dataFim,
            funcionarioId,
            servicoId));

    [HttpGet("HorariosDisponiveis")]
    public async Task<ActionResult<List<DateTime>>> Horarios(
        string slugEmpresa,
        int funcionarioId,
        int servicoId,
        DateTime data)
     => Ok(await _bll.ObterHorariosDisponiveisPublicoAsync(slugEmpresa, funcionarioId, servicoId, data));

    [HttpGet("Publico/{slug}")]
    public async Task<ActionResult<EmpresaPublicoDTO>> ObterPublico(string slug)
    {
        var result = await _bll.ObterDadosPublicosAsync(slug);

        if (result == null)
            return NotFound("Empresa não encontrada.");

        return Ok(result);
    }

    [HttpPost("Publico")]
    public async Task<ActionResult<RetornoDTO<bool>>> CriarPublico(
        [FromBody] AgendamentoPublicoDTO dto)
    {
        var ip = _httpContext.HttpContext?.Connection.RemoteIpAddress?.ToString();

        if (ip == null || !_rateLimiter.PodeAgendar(ip))
            return BadRequest(new RetornoDTO<bool>(false,
                "Limite diário de agendamentos atingido. Tente novamente amanhã."));

        var result = await _bll.CriarPublicoAsync(dto);

        if (!result.Conteudo)
            return BadRequest(result);

        return Ok(result);
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpPost("Cadastrar")]
    public async Task<ActionResult<RetornoDTO<bool>>> Post(AgendamentoDTO dto)
    {
        var result = await _bll.CriarAsync(dto);

        if (!result.Conteudo)
            return BadRequest(result);

        return Ok(result);
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpPut("Editar/{id:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Put(int id, AgendamentoDTO dto)
    {
        var result = await _bll.EditarAsync(id, dto);

        if (!result.Conteudo)
            return BadRequest(result);

        return Ok(result);
    }

#if !DEBUG
    [Authorize]
#endif
    [HttpDelete("Deletar/{id:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Delete(int id)
        => Ok(await _bll.ExcluirAsync(id));

#if !DEBUG
    [Authorize]
#endif
    [HttpPatch("Confirmar/{id:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Confirmar(int id)
        => Ok(await _bll.ConfirmarAsync(id));

#if !DEBUG
    [Authorize]
#endif
    [HttpPatch("Cancelar/{id:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Cancelar(int id)
        => Ok(await _bll.CancelarAsync(id));

#if !DEBUG
    [Authorize]
#endif
    [HttpPatch("Finalizar/{id:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Finalizar(int id)
        => Ok(await _bll.FinalizarAsync(id));

#if !DEBUG
    [Authorize]
#endif
    [HttpPatch("NaoCompareceu/{id:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> MarcarNaoCompareceu(int id)
        => Ok(await _bll.MarcarNaoCompareceuAsync(id));

#if !DEBUG
    [Authorize]
#endif
    [HttpPatch("Reagendar/{id:int}")]
    public async Task<ActionResult<RetornoDTO<bool>>> Reagendar(
        int id,
        [FromQuery] DateTime novoInicio,
        [FromQuery] DateTime novoFim)
        => Ok(await _bll.ReagendarAsync(id, novoInicio, novoFim));
}