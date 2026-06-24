using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Utils;
using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.BLL.Entities;

public class FuncionarioBloqueioBLL : IFuncionarioBloqueioBLL
{
    private readonly IFuncionarioBloqueioDAL _dal;
    private readonly IFuncionarioDAL _funcionarioDAL;
    private readonly IUsuarioContexto _usuarioContexto;

    public FuncionarioBloqueioBLL(
        IFuncionarioBloqueioDAL dal,
        IFuncionarioDAL funcionarioDAL,
        IUsuarioContexto usuarioContexto)
    {
        _dal = dal;
        _funcionarioDAL = funcionarioDAL;
        _usuarioContexto = usuarioContexto;
    }

    public async Task<List<FuncionarioBloqueioDTO>> ObterPorFuncionarioAsync(int funcionarioId)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        var bloqueios = await _dal
            .GetQuery()
            .Where(x =>
                x.EmpresaId == empresaId &&
                x.FuncionarioId == funcionarioId &&
                x.Ativo)
            .ToListAsync();

        return bloqueios.Select(x => new FuncionarioBloqueioDTO
        {
            Id = x.Id,
            FuncionarioId = x.FuncionarioId,
            Motivo = x.Motivo,
            Recorrente = x.Recorrente,
            DiaSemana = x.DiaSemana,
            DataInicio = x.DataInicio != null
                ? DateTimeHelper.ToBrasil(x.DataInicio.Value)
                : null,
            DataFim = x.DataFim != null
                ? DateTimeHelper.ToBrasil(x.DataFim.Value)
                : null,
            HoraInicio = x.HoraInicio,
            HoraFim = x.HoraFim,
            Ativo = x.Ativo
        }).ToList();
    }

    public async Task<RetornoDTO<bool>> CriarAsync(FuncionarioBloqueioDTO dto)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(false, "Empresa inválida.");

        var funcionario = await _funcionarioDAL.GetByIdAsync(dto.FuncionarioId);

        if (funcionario == null || funcionario.EmpresaId != empresaId)
            return new(false, "Funcionário inválido.");

        if (string.IsNullOrWhiteSpace(dto.Motivo))
            return new(false, "Motivo obrigatório.");

        if (dto.Recorrente)
        {
            if (dto.DiaSemana == null)
                return new(false, "Selecione o dia da semana.");

            dto.DataInicio = null;
            dto.DataFim = null;
        }
        else
        {
            if (dto.DataInicio == null || dto.DataFim == null)
                return new(false, "Informe o período do bloqueio.");

            dto.DataInicio = DateTimeHelper.ToUtc(dto.DataInicio.Value);
            dto.DataFim = DateTimeHelper.ToUtc(dto.DataFim.Value);

            if (dto.DataInicio > dto.DataFim)
                return new(false, "Período inválido.");

            dto.DiaSemana = null;
        }

        if (dto.DiaInteiro)
        {
            dto.HoraInicio = TimeSpan.Zero;
            dto.HoraFim = new TimeSpan(23, 59, 59);
        }
        else
        {
            if (dto.HoraInicio == null || dto.HoraFim == null)
                return new(false, "Informe o horário do bloqueio.");

            if (dto.HoraInicio >= dto.HoraFim)
                return new(false, "Intervalo de horário inválido.");
        }

        var conflito = await _dal
            .GetQuery()
            .AnyAsync(x =>
                x.EmpresaId == empresaId &&
                x.FuncionarioId == dto.FuncionarioId &&
                x.Ativo &&
                dto.HoraInicio < x.HoraFim &&
                dto.HoraFim > x.HoraInicio &&
                (
                    (dto.Recorrente && x.Recorrente && x.DiaSemana == dto.DiaSemana)
                    ||
                    (!dto.Recorrente && !x.Recorrente &&
                     dto.DataInicio <= x.DataFim &&
                     dto.DataFim >= x.DataInicio)
                )
            );

        if (conflito)
            return new(false, "Já existe bloqueio nesse período.");

        dto.EmpresaId = empresaId.Value;
        dto.Ativo = true;

        await _dal.CreateAsync(dto);

        return new(true, "Bloqueio criado.");
    }

    public async Task<RetornoDTO<bool>> ExcluirAsync(int id)
    {
        var bloqueio = await _dal.GetByIdAsync(id);

        if (bloqueio == null)
            return new(false, "Não encontrado.");

        bloqueio.Ativo = false;

        await _dal.EditAsync(id, bloqueio);

        return new(true, "Bloqueio removido.");
    }
}