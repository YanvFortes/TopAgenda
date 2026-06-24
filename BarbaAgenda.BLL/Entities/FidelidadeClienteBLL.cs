using AutoMapper;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.BLL.Entities;

public class FidelidadeClienteBLL : IFidelidadeClienteBLL
{
    private readonly IFidelidadeClienteDAL _fidelidadeDAL;
    private readonly IRegraFidelidadeDAL _regraDAL;
    private readonly IUsuarioContexto _usuarioContexto;
    private readonly IMapper _mapper;

    public FidelidadeClienteBLL(
        IFidelidadeClienteDAL fidelidadeDAL,
        IRegraFidelidadeDAL regraDAL,
        IUsuarioContexto usuarioContexto,
        IMapper mapper)
    {
        _fidelidadeDAL = fidelidadeDAL;
        _regraDAL = regraDAL;
        _usuarioContexto = usuarioContexto;
        _mapper = mapper;
    }

    public async Task<List<FidelidadeClienteDTO>> ObterPorClienteAsync(int clienteId)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        return await _fidelidadeDAL
            .GetQuery()
            .Where(x => x.EmpresaId == empresaId && x.ClienteId == clienteId)
            .Select(x => new FidelidadeClienteDTO
            {
                Id = x.Id,
                ClienteId = x.ClienteId,
                ServicoId = x.ServicoId,
                QuantidadeAtual = x.QuantidadeAtual,
                PremioDisponivel = x.PremioDisponivel,
                NomeServico = x.Servico.Nome
            })
            .ToListAsync();
    }

    public async Task<RetornoDTO<bool>> RegistrarServicoAsync(int clienteId, int servicoId)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        var regra = await _regraDAL
            .GetQuery()
            .FirstOrDefaultAsync(x =>
                x.EmpresaId == empresaId &&
                x.ServicoId == servicoId &&
                x.Ativa);

        if (regra == null)
            return new(true, "Serviço não possui regra de fidelidade.");

        var fidelidade = await _fidelidadeDAL
            .GetQuery(false)
            .FirstOrDefaultAsync(x =>
                x.EmpresaId == empresaId &&
                x.ClienteId == clienteId &&
                x.ServicoId == servicoId);

        if (fidelidade == null)
        {
            await _fidelidadeDAL.CreateAsync(new FidelidadeClienteDTO
            {
                EmpresaId = empresaId.Value,
                ClienteId = clienteId,
                ServicoId = servicoId,
                QuantidadeAtual = 1,
                PremioDisponivel = regra.QuantidadeNecessaria == 1
            });

            return new(true, "Pontos atualizados.");
        }

        fidelidade.QuantidadeAtual++;
        fidelidade.DataUltimaAtualizacao = DateTime.UtcNow;

        if (fidelidade.QuantidadeAtual >= regra.QuantidadeNecessaria)
            fidelidade.PremioDisponivel = true;

        await _fidelidadeDAL.CreateAsync(_mapper.Map<FidelidadeClienteDTO>(fidelidade));

        return new(true, "Pontos atualizados.");
    }

    public async Task<RetornoDTO<bool>> ConsumirPremioAsync(int clienteId, int servicoId)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        var fidelidade = await _fidelidadeDAL
            .GetQuery(false)
            .FirstOrDefaultAsync(x =>
                x.EmpresaId == empresaId &&
                x.ClienteId == clienteId &&
                x.ServicoId == servicoId);

        if (fidelidade == null || !fidelidade.PremioDisponivel)
            return new(false, "Prêmio não disponível.");

        fidelidade.QuantidadeAtual = 0;
        fidelidade.PremioDisponivel = false;
        fidelidade.DataUltimaAtualizacao = DateTime.UtcNow;

        await _fidelidadeDAL.EditAsync(fidelidade.Id, _mapper.Map<FidelidadeClienteDTO>(fidelidade));

        return new(true, "Prêmio consumido.");
    }
}