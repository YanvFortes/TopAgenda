using AutoMapper;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.BLL.Entities;

public class RegraFidelidadeBLL : IRegraFidelidadeBLL
{
    private readonly IRegraFidelidadeDAL _regraDAL;
    private readonly IUsuarioContexto _usuarioContexto;
    private readonly IMapper _mapper;

    public RegraFidelidadeBLL(
        IRegraFidelidadeDAL regraDAL,
        IUsuarioContexto usuarioContexto,
        IMapper mapper)
    {
        _regraDAL = regraDAL;
        _usuarioContexto = usuarioContexto;
        _mapper = mapper;
    }

    public async Task<List<RegraFidelidadeDTO>> ObterPorServicoAsync(int servicoId)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        return await _regraDAL
            .GetQuery()
            .Where(x => x.EmpresaId == empresaId && x.ServicoId == servicoId)
            .Select(x => new RegraFidelidadeDTO
            {
                Id = x.Id,
                ServicoId = x.ServicoId,
                QuantidadeNecessaria = x.QuantidadeNecessaria,
                Ativa = x.Ativa
            })
            .ToListAsync();
    }

    public async Task<RetornoDTO<bool>> CriarAsync(RegraFidelidadeDTO dto)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        if (dto.QuantidadeNecessaria <= 0)
            return new(false, "Quantidade inválida.");

        var existeAtiva = await _regraDAL
            .GetQuery()
            .AnyAsync(x =>
                x.EmpresaId == empresaId &&
                x.ServicoId == dto.ServicoId &&
                x.Ativa);

        if (existeAtiva)
            return new(false, "Já existe regra ativa para este serviço.");

        dto.EmpresaId = empresaId.Value;
        dto.DataCriacao = DateTime.UtcNow;

        await _regraDAL.CreateAsync(dto);

        return new(true, "Regra criada.");
    }

    public async Task<RetornoDTO<bool>> EditarAsync(int id, RegraFidelidadeDTO dto)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        var regra = await _regraDAL
            .GetQuery()
            .FirstOrDefaultAsync(x => x.Id == id && x.EmpresaId == empresaId);

        if (regra == null)
            return new(false, "Regra não encontrada.");

        await _regraDAL.EditAsync(id, _mapper.Map<RegraFidelidadeDTO>(regra));

        return new(true, "Atualizada.");
    }

    public Task<RetornoDTO<bool>> AtivarAsync(int id)
        => AlterarStatus(id, true);

    public Task<RetornoDTO<bool>> DesativarAsync(int id)
        => AlterarStatus(id, false);

    private async Task<RetornoDTO<bool>> AlterarStatus(int id, bool ativa)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        var regra = await _regraDAL
            .GetQuery(false)
            .FirstOrDefaultAsync(x => x.Id == id && x.EmpresaId == empresaId);

        if (regra == null)
            return new(false, "Regra não encontrada.");

        regra.Ativa = ativa;

        await _regraDAL.EditAsync(regra.Id, _mapper.Map<RegraFidelidadeDTO>(regra));

        return new(true, "Status alterado.");
    }

    public async Task<RetornoDTO<bool>> ExcluirAsync(int id)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        var regra = await _regraDAL
            .GetQuery()
            .FirstOrDefaultAsync(x => x.Id == id && x.EmpresaId == empresaId);

        if (regra == null)
            return new(false, "Regra não encontrada.");

        await _regraDAL.DeleteAsync(id);

        return new(true, "Excluída.");
    }
}