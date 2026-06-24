using AutoMapper;
using AutoMapper.QueryableExtensions;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Services.Interfaces;
using BarbaAgenda.BLL.Utils;
using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DAL.Entities;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Enums;
using BarbaAgenda.DTO.Public;
using BarbaAgenda.DTO.Utils;
using BarbaAgenda.DTO.Whatsapp.Message;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.BLL.Entities;

public class AgendamentoBLL : IAgendamentoBLL
{
    private readonly IAgendamentoDAL _agendamentoDAL;
    private readonly IFuncionarioDAL _funcionarioDAL;
    private readonly IServicoDAL _servicoDAL;
    private readonly IClienteDAL _clienteDAL;
    private readonly IEmpresaDAL _empresaDAL;
    private readonly IUsuarioDAL _usuarioDAL;
    private readonly IFuncionarioDisponibilidadeDAL _disponibilidadeDAL;
    private readonly IFuncionarioBloqueioDAL _bloqueioDAL;
    private readonly IPerfilDAL _perfilDAL;
    private readonly IPlanoUtils _planoUtils;
    private readonly IUsuarioContexto _usuarioContexto;
    private readonly IMapper _mapper;
    private readonly IWhatsappService _whatsappService;
    private readonly IFidelidadeClienteBLL _fidelidadeClienteBLL;
    private readonly IEmailUtils _emailUtils;

    public AgendamentoBLL(
        IAgendamentoDAL agendamentoDAL,
        IFuncionarioDAL funcionarioDAL,
        IServicoDAL servicoDAL,
        IClienteDAL clienteDAL,
        IEmpresaDAL empresaDAL,
        IUsuarioDAL usuarioDAL,
        IFuncionarioDisponibilidadeDAL disponibilidadeDAL,
        IFuncionarioBloqueioDAL bloqueioDAL,
        IPerfilDAL perfilDAL,
        IPlanoUtils planoUtils,
        IUsuarioContexto usuarioContexto,
        IMapper mapper,
        IWhatsappService whatsappService,
        IFidelidadeClienteBLL fidelidadeClienteBLL,
        IEmailUtils emailUtils)
    {
        _agendamentoDAL = agendamentoDAL;
        _funcionarioDAL = funcionarioDAL;
        _servicoDAL = servicoDAL;
        _clienteDAL = clienteDAL;
        _empresaDAL = empresaDAL;
        _usuarioDAL = usuarioDAL;
        _disponibilidadeDAL = disponibilidadeDAL;
        _bloqueioDAL = bloqueioDAL;
        _perfilDAL = perfilDAL;
        _planoUtils = planoUtils;
        _usuarioContexto = usuarioContexto;
        _mapper = mapper;
        _whatsappService = whatsappService;
        _emailUtils = emailUtils;
        _fidelidadeClienteBLL = fidelidadeClienteBLL;
    }

    public async Task<PagedResultDTO<AgendamentoDTO>> ObterPaginadoAsync(
        int page,
        int size,
        string? search)
    {
        if (page <= 0) page = 1;
        if (size <= 0) size = 10;

        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(new List<AgendamentoDTO>(), 0, search ?? "");

        var query = _agendamentoDAL.GetQuery(true)
            .Where(x => x.EmpresaId == empresaId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var like = $"%{search.Trim()}%";
            query = query.Where(x =>
                EF.Functions.ILike(x.Cliente!.Nome, like) ||
                EF.Functions.ILike(x.Funcionario!.Nome, like));
        }

        var total = await query.CountAsync();

        var itens = await query
            .OrderByDescending(x => x.Inicio)
            .Skip((page - 1) * size)
            .Take(size)
            .ProjectTo<AgendamentoDTO>(_mapper.ConfigurationProvider)
            .ToListAsync();

        foreach (var item in itens)
        {
            item.Inicio = DateTimeHelper.ToBrasil(item.Inicio);
            item.Fim = DateTimeHelper.ToBrasil(item.Fim);
        }

        return new(itens, total, search ?? "");
    }

    public async Task<List<AgendamentoDTO>> ObterAgendaPeriodoAsync(
        DateTime dataInicio,
        DateTime dataFim,
        int? funcionarioId,
        int? servicoId)
    {
        if (dataInicio > dataFim)
            return new();

        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new();

        var query = _agendamentoDAL.GetQuery(true)
            .Where(x =>
                x.EmpresaId == empresaId &&
                x.Inicio >= dataInicio &&
                x.Inicio <= dataFim);

        if (funcionarioId.HasValue)
            query = query.Where(x => x.FuncionarioId == funcionarioId.Value);

        if (servicoId.HasValue)
            query = query.Where(x => x.ServicoId == servicoId.Value);

        return await query
            .OrderBy(x => x.Inicio)
            .ProjectTo<AgendamentoDTO>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<List<DateTime>> ObterHorariosDisponiveisPublicoAsync(
    string slugEmpresa,
    int funcionarioId,
    int servicoId,
    DateTime data)
    {
        data = DateTimeHelper.ToBrasil(data).Date;

        var empresa = await _empresaDAL
            .GetQuery(true)
            .FirstOrDefaultAsync(x => x.Slug == slugEmpresa);

        if (empresa == null)
            return new();

        var empresaId = empresa.Id;

        var servico = await _servicoDAL
            .GetQuery(true)
            .FirstOrDefaultAsync(x =>
                x.Id == servicoId &&
                x.EmpresaId == empresaId);

        if (servico == null)
            return new();

        var duracao = servico.DuracaoMinutos;

        var disponibilidade = await _disponibilidadeDAL
            .GetQuery(true)
            .Where(x =>
                x.EmpresaId == empresaId &&
                x.FuncionarioId == funcionarioId &&
                (int)x.DiaSemana == (int)data.DayOfWeek)
            .ToListAsync();

        var bloqueios = await _bloqueioDAL
            .GetQuery(true)
            .Where(x =>
                x.EmpresaId == empresaId &&
                x.FuncionarioId == funcionarioId &&
                x.Ativo)
            .ToListAsync();

        var agendamentos = await _agendamentoDAL
            .GetQuery(true)
            .Where(x =>
                x.EmpresaId == empresaId &&
                x.FuncionarioId == funcionarioId &&
                x.Inicio.Date == DateTimeHelper.ToUtc(data).Date &&
                x.Status != StatusAgendamento.Cancelado &&
                x.Status != StatusAgendamento.NaoCompareceu)
            .ToListAsync();

        var horarios = new List<DateTime>();

        foreach (var disp in disponibilidade)
        {
            var inicio = data.Add(disp.HoraInicio);
            var fim = data.Add(disp.HoraFim);

            while (inicio.AddMinutes(duracao) <= fim)
            {
                var slotFim = inicio.AddMinutes(duracao);

                var ocupado = agendamentos.Any(a =>
                {
                    var inicioAg = DateTimeHelper.ToBrasil(a.Inicio);
                    var fimAg = DateTimeHelper.ToBrasil(a.Fim);

                    return inicio < fimAg &&
                           slotFim > inicioAg;
                });

                var bloqueado = bloqueios.Any(b =>
                {
                    var inicioSlot = inicio;
                    var fimSlot = slotFim;

                    var dentroPeriodo = false;

                    if (!b.Recorrente)
                    {
                        if (b.DataInicio != null && b.DataFim != null)
                        {
                            var inicioPeriodo = DateTimeHelper.ToBrasil(b.DataInicio.Value).Date;
                            var fimPeriodo = DateTimeHelper.ToBrasil(b.DataFim.Value).Date;

                            dentroPeriodo = data.Date >= inicioPeriodo && data.Date <= fimPeriodo;
                        }
                    }
                    else
                    {
                        dentroPeriodo = b.DiaSemana == data.DayOfWeek;
                    }

                    if (!dentroPeriodo)
                        return false;

                    var inicioBloqueio = data.Add(b.HoraInicio ?? TimeSpan.Zero);
                    var fimBloqueio = data.Add(b.HoraFim ?? TimeSpan.Zero);

                    return inicioSlot < fimBloqueio &&
                           fimSlot > inicioBloqueio;
                });

                if (!ocupado && !bloqueado)
                    horarios.Add(inicio);

                inicio = inicio.AddMinutes(30);
            }
        }

        return horarios
            .Select(DateTimeHelper.ToUtc)
            .OrderBy(x => x)
            .ToList();
    }

    public async Task<AgendamentoDTO?> ObterPorIdAsync(int id)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null) return null;

        return await _agendamentoDAL.GetQuery(true)
            .Where(x => x.Id == id && x.EmpresaId == empresaId)
            .ProjectTo<AgendamentoDTO>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<EmpresaPublicoDTO?> ObterDadosPublicosAsync(string slug)
    {
        var empresa = await _empresaDAL
            .GetQuery(true)
            .FirstOrDefaultAsync(x => x.Slug == slug);

        if (empresa == null)
            return null;

        var funcionarios = await _funcionarioDAL
            .GetQuery(true)
            .Where(x => x.EmpresaId == empresa.Id && x.Ativo)
            .Select(x => new FuncionarioPublicoDTO
            {
                Id = x.Id,
                Nome = x.Nome
            })
            .ToListAsync();

        var servicos = await _servicoDAL
            .GetQuery(true)
            .Where(x => x.EmpresaId == empresa.Id && x.Ativo)
            .Select(x => new ServicoPublicoDTO
            {
                Id = x.Id,
                Nome = x.Nome,
                DuracaoMinutos = x.DuracaoMinutos,
                Preco = x.Preco
            })
            .ToListAsync();

        var perfil = await _perfilDAL
            .GetQuery(true)
            .Where(x => x.EmpresaId == empresa.Id)
            .Select(x => new PerfilPublicoDTO
            {
                LogoUrl = x.LogoUrl,
                CapaUrl = x.CapaUrl,
                Descricao = x.Descricao,
                Instagram = x.Instagram,
                WhatsApp = x.WhatsApp,
                CorPrimaria = x.CorPrimaria
            })
            .FirstOrDefaultAsync();

        return new EmpresaPublicoDTO
        {
            Nome = empresa.Nome,
            Slug = empresa.Slug,
            Perfil = perfil,
            Funcionarios = funcionarios,
            Servicos = servicos
        };
    }

    public async Task<RetornoDTO<bool>> CriarPublicoAsync(AgendamentoPublicoDTO dto)
    {
        var inicio = DateTimeHelper.ToUtc(dto.Inicio);

        if (inicio <= DateTime.UtcNow.AddHours(-3))
            return new(false, "Horário inválido.");

        var empresa = await _empresaDAL
            .GetQuery(true)
            .FirstOrDefaultAsync(x => x.Slug == dto.SlugEmpresa);

        if (empresa == null)
            return new(false, "Empresa não encontrada.");

        var empresaId = empresa.Id;

        var validacao = await _planoUtils.PodeCriarAgendamentoAsync(empresaId);

        if (!validacao.Conteudo)
            return validacao;

        var servico = await _servicoDAL
            .GetQuery(true)
            .FirstOrDefaultAsync(x =>
                x.Id == dto.ServicoId &&
                x.EmpresaId == empresaId &&
                x.Ativo);

        if (servico == null)
            return new(false, "Serviço inválido.");

        var funcionario = await _funcionarioDAL
            .GetQuery(true)
            .FirstOrDefaultAsync(x =>
                x.Id == dto.FuncionarioId &&
                x.EmpresaId == empresaId &&
                x.Ativo);

        if (funcionario == null)
            return new(false, "Funcionário inválido.");

        var duracao = servico.DuracaoMinutos;
        var fim = inicio.AddMinutes(duracao);

        var dataBrasil = DateTimeHelper.ToBrasil(inicio).Date;

        var disponibilidade = await _disponibilidadeDAL
            .GetQuery(true)
            .Where(x =>
                x.EmpresaId == empresaId &&
                x.FuncionarioId == funcionario.Id &&
                (int)x.DiaSemana == (int)dataBrasil.DayOfWeek)
            .ToListAsync();

        if (!disponibilidade.Any())
            return new(false, "Funcionário não atende nesse dia.");

        var dentroDisponibilidade = disponibilidade.Any(d =>
        {
            var inicioDisp = dataBrasil.Add(d.HoraInicio);
            var fimDisp = dataBrasil.Add(d.HoraFim);

            var inicioLocal = DateTimeHelper.ToBrasil(inicio);
            var fimLocal = DateTimeHelper.ToBrasil(fim);

            return inicioLocal >= inicioDisp && fimLocal <= fimDisp;
        });

        if (!dentroDisponibilidade)
            return new(false, "Horário fora da disponibilidade do funcionário.");

        var bloqueios = await _bloqueioDAL
            .GetQuery(true)
            .Where(x =>
                x.EmpresaId == empresaId &&
                x.FuncionarioId == funcionario.Id &&
                x.Ativo)
            .ToListAsync();

        var bloqueado = bloqueios.Any(b =>
            (!b.Recorrente &&
             b.DataInicio != null &&
             b.DataFim != null &&
             dataBrasil >= b.DataInicio.Value.Date &&
             dataBrasil <= b.DataFim.Value.Date)
            ||
            (b.Recorrente && b.DiaSemana == dataBrasil.DayOfWeek));

        if (bloqueado)
            return new(false, "Funcionário indisponível nesse horário.");

        var conflito = await _agendamentoDAL
            .GetQuery(true)
            .AnyAsync(x =>
                x.EmpresaId == empresaId &&
                x.FuncionarioId == funcionario.Id &&
                x.Status != StatusAgendamento.Cancelado &&
                x.Status != StatusAgendamento.NaoCompareceu &&
                inicio < x.Fim &&
                fim > x.Inicio);

        if (conflito)
            return new(false, "Horário indisponível.");

        var telefone = new string(dto.TelefoneCliente.Where(char.IsDigit).ToArray());

        var cliente = await _clienteDAL
            .GetQuery(true)
            .FirstOrDefaultAsync(x =>
                x.Telefone == telefone &&
                x.EmpresaId == empresaId);

        ClienteDTO clienteDTO;

        if (cliente == null)
        {
            clienteDTO = await _clienteDAL.CreateAsync(new ClienteDTO
            {
                EmpresaId = empresaId,
                Nome = dto.NomeCliente,
                Telefone = telefone,
                Email = dto.EmailCliente,
                DataCriacao = DateTime.UtcNow
            });
        }
        else
        {
            clienteDTO = _mapper.Map<ClienteDTO>(cliente);
        }

        var funcionarioServico = await _funcionarioDAL
            .GetQuery(true)
            .SelectMany(f => f.FuncionarioServicos)
            .FirstOrDefaultAsync(x =>
                x.EmpresaId == empresaId &&
                x.FuncionarioId == funcionario.Id &&
                x.ServicoId == servico.Id);

        var valorServico = funcionarioServico?.PrecoPersonalizado ?? servico.Preco;

        decimal? valorComissao = null;

        if (funcionarioServico != null)
        {
            if (funcionarioServico.ValorFixoComissao.HasValue)
                valorComissao = funcionarioServico.ValorFixoComissao;

            else if (funcionarioServico.PercentualComissao > 0)
                valorComissao = valorServico * (funcionarioServico.PercentualComissao / 100);
        }

        var agendamentoDTO = new AgendamentoDTO
        {
            EmpresaId = empresaId,
            ClienteId = clienteDTO.Id,
            FuncionarioId = funcionario.Id,
            ServicoId = servico.Id,
            Inicio = inicio.AddHours(-3),
            Fim = fim.AddHours(-3),
            ValorServico = valorServico,
            ValorComissao = valorComissao ?? 0,
            Status = StatusAgendamento.Pendente,
            DataCriacao = DateTime.UtcNow.AddHours(-3)
        };

        await _agendamentoDAL.CreateAsync(agendamentoDTO);

        var usuario = await _usuarioDAL
           .GetQuery(true)
           .FirstOrDefaultAsync(x => x.EmpresaId == empresa.Id);

        if (usuario != null && !string.IsNullOrWhiteSpace(usuario.Email))
        {
            await _emailUtils.EnviarAvisoAgendamentoDonoAsync(
                  email: usuario.Email,
                  nomeEmpresa: empresa.Nome,
                  nomeCliente: clienteDTO.Nome,
                  telefoneCliente: clienteDTO.Telefone ?? "",
                  nomeServico: servico.Nome,
                  nomeFuncionario: funcionario.Nome,
                  inicio: DateTimeHelper.ToBrasil(inicio));
        }

        if (empresa.Assinatura?.Plano != null &&
            empresa.Assinatura.Plano.Id >= 2 &&
            empresa.Assinatura.Status == StatusAssinatura.Ativa)
        {
            await EnviarWhatsappNovoAgendamento(
                empresa,
                funcionario,
                clienteDTO,
                servico,
                inicio);
        }

        return new(true, "Agendamento realizado com sucesso.");
    }

    public async Task<RetornoDTO<bool>> CriarAsync(AgendamentoDTO dto)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(false, "Empresa inválida.");

        dto.Inicio = DateTimeHelper.ToUtc(dto.Inicio).AddHours(-3);
        dto.Fim = DateTimeHelper.ToUtc(dto.Fim).AddHours(-3);

        if (dto.Inicio >= dto.Fim)
            return new(false, "Horário inválido.");

        var dataBrasil = DateTimeHelper.ToBrasil(dto.Inicio).Date;

        var cliente = await _clienteDAL
            .GetQuery(true)
            .FirstOrDefaultAsync(x =>
                x.Id == dto.ClienteId &&
                x.EmpresaId == empresaId);

        if (cliente == null)
            return new(false, "Cliente inválido.");

        var funcionario = await _funcionarioDAL
            .GetQuery(true)
            .FirstOrDefaultAsync(x =>
                x.Id == dto.FuncionarioId &&
                x.EmpresaId == empresaId &&
                x.Ativo);

        if (funcionario == null)
            return new(false, "Funcionário inválido.");

        var servico = await _servicoDAL
            .GetQuery(true)
            .FirstOrDefaultAsync(x =>
                x.Id == dto.ServicoId &&
                x.EmpresaId == empresaId &&
                x.Ativo);

        if (servico == null)
            return new(false, "Serviço inválido.");

        var funcionarioServico = await _funcionarioDAL
            .GetQuery(true)
            .SelectMany(f => f.FuncionarioServicos)
            .FirstOrDefaultAsync(x =>
                x.EmpresaId == empresaId &&
                x.FuncionarioId == funcionario.Id &&
                x.ServicoId == servico.Id);

        var valorServico = funcionarioServico?.PrecoPersonalizado ?? servico.Preco;

        decimal? valorComissao = null;

        if (funcionarioServico != null)
        {
            if (funcionarioServico.ValorFixoComissao.HasValue)
                valorComissao = funcionarioServico.ValorFixoComissao;

            else if (funcionarioServico.PercentualComissao > 0)
                valorComissao = valorServico * (funcionarioServico.PercentualComissao / 100);
        }

        var disponibilidade = await _disponibilidadeDAL
            .GetQuery(true)
            .Where(x =>
                x.EmpresaId == empresaId &&
                x.FuncionarioId == funcionario.Id &&
                (int)x.DiaSemana == (int)dataBrasil.DayOfWeek)
            .ToListAsync();

        if (!disponibilidade.Any())
            return new(false, "Funcionário não atende nesse dia.");

        var dentroDisponibilidade = disponibilidade.Any(d =>
        {
            var inicioDisp = dataBrasil.Add(d.HoraInicio);
            var fimDisp = dataBrasil.Add(d.HoraFim);

            var inicioLocal = DateTimeHelper.ToBrasil(dto.Inicio);
            var fimLocal = DateTimeHelper.ToBrasil(dto.Fim);

            return inicioLocal >= inicioDisp && fimLocal <= fimDisp;
        });

        if (!dentroDisponibilidade)
            return new(false, "Horário fora da disponibilidade do funcionário.");

        var bloqueios = await _bloqueioDAL
            .GetQuery(true)
            .Where(x =>
                x.EmpresaId == empresaId &&
                x.FuncionarioId == funcionario.Id &&
                x.Ativo)
            .ToListAsync();

        var bloqueado = bloqueios.Any(b =>
            (!b.Recorrente &&
             b.DataInicio != null &&
             b.DataFim != null &&
             dataBrasil >= b.DataInicio.Value.Date &&
             dataBrasil <= b.DataFim.Value.Date)
            ||
            (b.Recorrente && b.DiaSemana == dataBrasil.DayOfWeek));

        if (bloqueado)
            return new(false, "Funcionário indisponível nesse horário.");

        var conflito = await _agendamentoDAL
            .GetQuery(true)
            .AnyAsync(x =>
                x.EmpresaId == empresaId &&
                x.FuncionarioId == dto.FuncionarioId &&
                x.Status != StatusAgendamento.Cancelado &&
                x.Status != StatusAgendamento.NaoCompareceu &&
                dto.Inicio < x.Fim &&
                dto.Fim > x.Inicio);

        if (conflito)
            return new(false, "Já existe agendamento nesse horário.");

        dto.EmpresaId = empresaId.Value;
        dto.Status = StatusAgendamento.Pendente;
        dto.DataCriacao = DateTime.UtcNow.AddHours(-3);
        dto.ValorServico = valorServico;
        dto.ValorComissao = valorComissao ?? 0;

        await _agendamentoDAL.CreateAsync(dto);

        return new(true, "Agendamento criado.");
    }

    public async Task<RetornoDTO<bool>> EditarAsync(int id, AgendamentoDTO dto)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(false, "Empresa inválida.");

        var agendamento = await _agendamentoDAL.GetByIdAsync(id);

        if (agendamento == null || agendamento.EmpresaId != empresaId)
            return new(false, "Agendamento não encontrado.");

        if (agendamento.Status == StatusAgendamento.Finalizado)
            return new(false, "Agendamento finalizado não pode ser editado.");

        if (dto.Inicio >= dto.Fim)
            return new(false, "Horário inválido.");

        agendamento.Inicio = dto.Inicio;
        agendamento.Fim = dto.Fim;
        agendamento.FuncionarioId = dto.FuncionarioId;
        agendamento.ServicoId = dto.ServicoId;
        agendamento.ClienteId = dto.ClienteId;

        await _agendamentoDAL.EditAsync(id, agendamento);

        return new(true, "Agendamento atualizado.");
    }

    public async Task<RetornoDTO<bool>> ExcluirAsync(int id)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(false, "Empresa inválida.");

        var agendamento = await _agendamentoDAL.GetByIdAsync(id);

        if (agendamento == null || agendamento.EmpresaId != empresaId)
            return new(false, "Agendamento não encontrado.");

        if (agendamento.Status == StatusAgendamento.Finalizado)
            return new(false, "Agendamento finalizado não pode ser excluído.");

        await _agendamentoDAL.DeleteAsync(id);

        return new(true, "Agendamento excluído.");
    }

    public async Task<RetornoDTO<bool>> ReagendarAsync(
    int id,
    DateTime novoInicio,
    DateTime novoFim)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(false, "Empresa inválida.");

        if (novoInicio >= novoFim)
            return new(false, "Horário inválido.");

        var agendamento = await _agendamentoDAL.GetByIdAsync(id);

        if (agendamento == null || agendamento.EmpresaId != empresaId)
            return new(false, "Agendamento não encontrado.");

        if (agendamento.Status == StatusAgendamento.Finalizado)
            return new(false, "Agendamento finalizado não pode ser reagendado.");

        var conflito = await _agendamentoDAL.GetQuery(true)
            .AnyAsync(x =>
                x.EmpresaId == empresaId &&
                x.FuncionarioId == agendamento.FuncionarioId &&
                x.Id != id &&
                x.Status != StatusAgendamento.Cancelado &&
                x.Status != StatusAgendamento.NaoCompareceu &&
                novoInicio < x.Fim.AddHours(-3) &&
                novoFim > x.Inicio.AddHours(-3));

        if (conflito)
            return new(false, "Horário indisponível.");

        agendamento.Inicio = novoInicio;
        agendamento.Fim = novoFim;
        agendamento.Status = StatusAgendamento.Pendente;

        await _agendamentoDAL.EditAsync(id, agendamento);

        return new(true, "Agendamento reagendado.");
    }

    public async Task<RetornoDTO<bool>> ConfirmarAsync(int id)
    {
        var resultado = await AlterarStatus(id, StatusAgendamento.Confirmado);

        if (!resultado.Conteudo)
            return resultado;

        var empresaId = _usuarioContexto.ObterEmpresaId();

        var agendamento = await _agendamentoDAL.GetQuery(true)
            .Include(x => x.Cliente)
            .Include(x => x.Funcionario)
            .Include(x => x.Servico)
            .Include(x => x.Empresa)
            .FirstOrDefaultAsync(x => x.Id == id && x.EmpresaId == empresaId);

        if (agendamento?.Cliente?.Email != null)
        {
            try
            {
                await _emailUtils.EnviarConfirmacaoAgendamentoClienteAsync(
                    email: agendamento.Cliente.Email,
                    nomeCliente: agendamento.Cliente.Nome,
                    nomeEmpresa: agendamento.Empresa.Nome,
                    nomeServico: agendamento.Servico.Nome,
                    nomeFuncionario: agendamento.Funcionario.Nome,
                    valorServico: agendamento.ValorServico,
                    inicio: DateTimeHelper.ToBrasil(agendamento.Inicio));
            }
            catch { }
        }

        return resultado;
    }

    public Task<RetornoDTO<bool>> CancelarAsync(int id)
        => AlterarStatus(id, StatusAgendamento.Cancelado);

    public async Task<RetornoDTO<bool>> FinalizarAsync(int id)
    {
        var resultado = await AlterarStatus(id, StatusAgendamento.Finalizado);

        if (!resultado.Conteudo)
            return resultado;

        var empresaId = _usuarioContexto.ObterEmpresaId();

        var agendamento = await _agendamentoDAL.GetQuery(true)
            .FirstOrDefaultAsync(x => x.Id == id && x.EmpresaId == empresaId.Value);

        if (agendamento != null)
        {
            try
            {
                await _fidelidadeClienteBLL.RegistrarServicoAsync(
                    agendamento.ClienteId,
                    agendamento.ServicoId);
            }
            catch { }
        }

        return resultado;
    }

    public Task<RetornoDTO<bool>> MarcarNaoCompareceuAsync(int id)
        => AlterarStatus(id, StatusAgendamento.NaoCompareceu);

    private async Task<RetornoDTO<bool>> AlterarStatus(int id, StatusAgendamento novoStatus)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(false, "Empresa inválida.");

        var agendamento = await _agendamentoDAL.GetByIdAsync(id);

        if (agendamento == null || agendamento.EmpresaId != empresaId)
            return new(false, "Agendamento não encontrado.");

        agendamento.Status = novoStatus;

        await _agendamentoDAL.EditAsync(id, agendamento);

        return new(true, "Status atualizado.");
    }

    private async Task EnviarWhatsappNovoAgendamento(
    Empresa empresa,
    Funcionario funcionario,
    ClienteDTO cliente,
    Servico servico,
    DateTime inicio)
    {
        if (string.IsNullOrWhiteSpace(empresa.Telefone))
            return;

        var telefone = new string(empresa.Telefone.Where(char.IsDigit).ToArray());

        if (telefone.Length < 10)
            return;

        try
        {
            await _whatsappService.EnviarTemplateAsync(new SendTemplateRequestDTO
            {
                To = telefone,
                Template = new TemplateSendDTO
                {
                    Name = "notificacao_agendamento",
                    Components =
                    [
                        new ComponentSendDTO
                    {
                        Parameters =
                        [
                            new()
                            {
                                ParameterName = "cliente",
                                Text = cliente.Nome
                            },
                            new()
                            {
                                ParameterName = "servico",
                                Text = servico.Nome
                            },
                            new()
                            {
                                ParameterName = "data",
                                Text = DateTimeHelper.ToBrasil(inicio).ToString("dd/MM/yyyy")
                            },
                            new()
                            {
                                ParameterName = "horario",
                                Text = DateTimeHelper.ToBrasil(inicio).ToString("HH:mm")
                            }
                        ]
                    }
                    ]
                }
            });
        }
        catch { }
    }
}