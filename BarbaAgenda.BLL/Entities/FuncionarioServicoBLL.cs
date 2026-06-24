using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DAO.Context;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.BLL.Entities;

public class FuncionarioServicoBLL : IFuncionarioServicoBLL
{
    private readonly AgendaDbContext _context;
    private readonly IUsuarioContexto _usuarioContexto;

    public FuncionarioServicoBLL(
        AgendaDbContext context,
        IUsuarioContexto usuarioContexto)
    {
        _context = context;
        _usuarioContexto = usuarioContexto;
    }

    public async Task<List<FuncionarioServicoConfigDTO>> ObterConfiguracaoAsync(int funcionarioId)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new List<FuncionarioServicoConfigDTO>();

        var servicos = await _context.Servicos
            .Where(x => x.EmpresaId == empresaId && x.Ativo)
            .ToListAsync();

        var vinculados = await _context.FuncionarioServicos
            .Where(x => x.EmpresaId == empresaId && x.FuncionarioId == funcionarioId)
            .ToListAsync();

        return servicos.Select(servico =>
        {
            var vinculo = vinculados.FirstOrDefault(x => x.ServicoId == servico.Id);

            return new FuncionarioServicoConfigDTO
            {
                ServicoId = servico.Id,
                ServicoNome = servico.Nome,
                Vinculado = vinculo != null,
                PercentualComissao = vinculo?.PercentualComissao ?? 0,
                ValorFixoComissao = vinculo?.ValorFixoComissao,
                PrecoPersonalizado = vinculo?.PrecoPersonalizado
            };
        }).ToList();
    }

    public async Task<List<FuncionarioServicoDTO>> ObterPorFuncionarioAsync(int funcionarioId)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new List<FuncionarioServicoDTO>();

        return await _context.FuncionarioServicos
            .Where(x => x.EmpresaId == empresaId && x.FuncionarioId == funcionarioId)
            .Select(x => new FuncionarioServicoDTO
            {
                FuncionarioId = x.FuncionarioId,
                ServicoId = x.ServicoId,
                PercentualComissao = x.PercentualComissao,
                ValorFixoComissao = x.ValorFixoComissao,
                PrecoPersonalizado = x.PrecoPersonalizado
            })
            .ToListAsync();
    }

    public async Task<RetornoDTO<bool>> VincularServicoAsync(FuncionarioServicoDTO dto)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(false, "Empresa inválida.");

        var existe = await _context.FuncionarioServicos.AnyAsync(x =>
            x.EmpresaId == empresaId &&
            x.FuncionarioId == dto.FuncionarioId &&
            x.ServicoId == dto.ServicoId);

        if (existe)
            return new(false, "Serviço já vinculado.");

        if (dto.PercentualComissao < 0 || dto.PercentualComissao > 100)
            return new(false, "Percentual inválido.");

        if (dto.PrecoPersonalizado.HasValue && dto.PrecoPersonalizado <= 0)
            return new(false, "Preço personalizado inválido.");

        _context.FuncionarioServicos.Add(new FuncionarioServico
        {
            EmpresaId = empresaId.Value,
            FuncionarioId = dto.FuncionarioId,
            ServicoId = dto.ServicoId,
            PercentualComissao = dto.PercentualComissao,
            ValorFixoComissao = dto.ValorFixoComissao,
            PrecoPersonalizado = dto.PrecoPersonalizado
        });

        await _context.SaveChangesAsync();

        return new(true, "Vinculado.");
    }

    public async Task<RetornoDTO<bool>> AtualizarServicoAsync(FuncionarioServicoDTO dto)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(false, "Empresa inválida.");

        var vinculo = await _context.FuncionarioServicos
            .FirstOrDefaultAsync(x =>
                x.EmpresaId == empresaId &&
                x.FuncionarioId == dto.FuncionarioId &&
                x.ServicoId == dto.ServicoId);

        if (vinculo == null)
            return new(false, "Vínculo não encontrado.");

        if (dto.PercentualComissao < 0 || dto.PercentualComissao > 100)
            return new(false, "Percentual inválido.");

        if (dto.PrecoPersonalizado.HasValue && dto.PrecoPersonalizado <= 0)
            return new(false, "Preço personalizado inválido.");

        vinculo.PercentualComissao = dto.PercentualComissao;
        vinculo.ValorFixoComissao = dto.ValorFixoComissao;
        vinculo.PrecoPersonalizado = dto.PrecoPersonalizado;

        await _context.SaveChangesAsync();

        return new(true, "Atualizado.");
    }

    public async Task<RetornoDTO<bool>> RemoverServicoAsync(int funcionarioId, int servicoId)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(false, "Empresa inválida.");

        var vinculo = await _context.FuncionarioServicos
            .FirstOrDefaultAsync(x =>
                x.EmpresaId == empresaId &&
                x.FuncionarioId == funcionarioId &&
                x.ServicoId == servicoId);

        if (vinculo == null)
            return new(false, "Vínculo não encontrado.");

        _context.FuncionarioServicos.Remove(vinculo);
        await _context.SaveChangesAsync();

        return new(true, "Removido.");
    }
}