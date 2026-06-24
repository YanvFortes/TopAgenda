using AutoMapper;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.EntityFrameworkCore;

public class FuncionarioDisponibilidadeBLL : IFuncionarioDisponibilidadeBLL
{
    private readonly IFuncionarioDisponibilidadeDAL _dal;
    private readonly IFuncionarioDAL _funcionarioDAL;
    private readonly IUsuarioContexto _usuarioContexto;
    private readonly IMapper _mapper;

    public FuncionarioDisponibilidadeBLL(
        IFuncionarioDisponibilidadeDAL dal,
        IFuncionarioDAL funcionarioDAL,
        IUsuarioContexto usuarioContexto,
        IMapper mapper)
    {
        _dal = dal;
        _funcionarioDAL = funcionarioDAL;
        _usuarioContexto = usuarioContexto;
        _mapper = mapper;
    }

    public async Task<List<FuncionarioDisponibilidadeDTO>> ObterPorFuncionarioAsync(int funcionarioId)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        return await _dal
            .GetQuery()
            .Where(x => x.EmpresaId == empresaId && x.FuncionarioId == funcionarioId)
            .Select(x => new FuncionarioDisponibilidadeDTO
            {
                Id = x.Id,
                FuncionarioId = x.FuncionarioId,
                DiaSemana = x.DiaSemana,
                HoraInicio = x.HoraInicio,
                HoraFim = x.HoraFim,
            })
            .ToListAsync();
    }

    public async Task<RetornoDTO<bool>> CriarAsync(FuncionarioDisponibilidadeDTO dto)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        if (dto.HoraInicio >= dto.HoraFim)
            return new(false, "Intervalo inválido.");

        var funcionario = await _funcionarioDAL.GetByIdAsync(dto.FuncionarioId);

        if (funcionario == null || funcionario.EmpresaId != empresaId)
            return new(false, "Funcionário inválido.");

        var conflito = await _dal
            .GetQuery()
            .AnyAsync(x =>
                x.EmpresaId == empresaId &&
                x.FuncionarioId == dto.FuncionarioId &&
                x.DiaSemana == dto.DiaSemana &&
                dto.HoraInicio < x.HoraFim &&
                dto.HoraFim > x.HoraInicio);

        if (conflito)
            return new(false, "Já existe disponibilidade nesse horário.");

        dto.EmpresaId = empresaId.Value;

        await _dal.CreateAsync(dto);

        return new(true, "Disponibilidade criada.");
    }

    public async Task<RetornoDTO<bool>> SalvarSemanaAsync(
    FuncionarioDisponibilidadeSemanaDTO dto)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        var existentes = await _dal
            .GetQuery()
            .Where(x => x.FuncionarioId == dto.FuncionarioId &&
                        x.EmpresaId == empresaId)
            .ToListAsync();

        foreach (var dia in dto.Dias)
        {
            var existente = existentes
                .FirstOrDefault(x => x.DiaSemana == dia.DiaSemana);

            if (dia.HoraInicio == null || dia.HoraFim == null)
            {
                if (existente != null)
                    await _dal.DeleteAsync(existente.Id);

                continue;
            }

            if (existente == null)
            {
                await _dal.CreateAsync(new FuncionarioDisponibilidadeDTO
                {
                    EmpresaId = empresaId.Value,
                    FuncionarioId = dto.FuncionarioId,
                    DiaSemana = dia.DiaSemana,
                    HoraInicio = dia.HoraInicio.Value,
                    HoraFim = dia.HoraFim.Value
                });
            }
            else
            {
                existente.HoraInicio = dia.HoraInicio.Value;
                existente.HoraFim = dia.HoraFim.Value;

                await _dal.EditAsync(existente.Id, _mapper.Map<FuncionarioDisponibilidadeDTO>(existente));
            }
        }

        return new(true, "Disponibilidade atualizada");
    }

    public async Task<RetornoDTO<bool>> ExcluirAsync(int id)
    {
        var disponibilidade = await _dal.GetByIdAsync(id);

        if (disponibilidade == null)
            return new(false, "Não encontrado.");

        await _dal.EditAsync(id, disponibilidade);

        return new(true, "Removido.");
    }
}