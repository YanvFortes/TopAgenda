using AutoMapper;
using AutoMapper.QueryableExtensions;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Utils;
using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DAO.Context;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.BLL.Entities;

public class FuncionarioBLL : IFuncionarioBLL
{
    private readonly IFuncionarioDAL _dal;
    private readonly IUsuarioContexto _usuarioContexto;
    private readonly IPlanoUtils _planoUtils;
    private readonly AgendaDbContext _context;
    private readonly IMapper _mapper;

    public FuncionarioBLL(
        IFuncionarioDAL dal,
        IUsuarioContexto usuarioContexto,
        IPlanoUtils planoUtils,
        AgendaDbContext context,
        IMapper mapper)
    {
        _dal = dal;
        _planoUtils = planoUtils;
        _usuarioContexto = usuarioContexto;
        _context = context;
        _mapper = mapper;
    }

    public async Task<PagedResultDTO<FuncionarioDTO>> ObterPaginadoAsync(
        int page, int size, string? search)
    {
        if (page <= 0) page = 1;
        if (size <= 0) size = 10;

        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(new List<FuncionarioDTO>(), 0, search ?? "");

        var query = _dal.GetQuery(true)
            .Where(x => x.EmpresaId == empresaId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var like = $"%{search.Trim()}%";
            query = query.Where(x => EF.Functions.ILike(x.Nome, like));
        }

        var total = await query.CountAsync();

        var itens = await query
            .OrderBy(x => x.Nome)
            .Skip((page - 1) * size)
            .Take(size)
            .ProjectTo<FuncionarioDTO>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new(itens, total, search ?? "");
    }

    public async Task<List<FuncionarioDTO>> ObterAtivosAsync()
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new();

        return await _dal.GetQuery(true)
            .Where(x => x.EmpresaId == empresaId && x.Ativo)
            .ProjectTo<FuncionarioDTO>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<FuncionarioDTO?> ObterPorIdAsync(int id)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null) return null;

        return await _dal.GetQuery(true)
            .Where(x => x.Id == id && x.EmpresaId == empresaId)
            .ProjectTo<FuncionarioDTO>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<RetornoDTO<bool>> CriarAsync(FuncionarioDTO dto)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(false, "Empresa inválida.");

        if (string.IsNullOrWhiteSpace(dto.Nome))
            return new(false, "Nome é obrigatório.");

        dto.EmpresaId = empresaId.Value;
        dto.Ativo = true;
        dto.DataCriacao = DateTime.UtcNow;

        var validacao = await _planoUtils.PodeCriarFuncionarioAsync(empresaId.Value);

        if (!validacao.Conteudo)
            return validacao;

        await _dal.CreateAsync(dto);

        return new(true, "Funcionário criado.");
    }

    public async Task<RetornoDTO<bool>> EditarAsync(int id, FuncionarioDTO dto)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(false, "Empresa inválida.");

        var funcionario = await _dal.GetQuery(false)
            .FirstOrDefaultAsync(x => x.Id == id && x.EmpresaId == empresaId);

        if (funcionario == null)
            return new(false, "Funcionário não encontrado.");

        funcionario.Nome = dto.Nome;
        funcionario.Funcao = dto.Funcao;

        await _context.SaveChangesAsync();

        return new(true, "Atualizado.");
    }

    public async Task<RetornoDTO<bool>> ExcluirAsync(int id)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(false, "Empresa inválida.");

        var funcionario = await _dal.GetQuery(false)
            .Include(x => x.Agendamentos)
            .FirstOrDefaultAsync(x => x.Id == id && x.EmpresaId == empresaId);

        if (funcionario == null)
            return new(false, "Funcionário não encontrado.");

        if (funcionario.Agendamentos?.Any() == true)
        {
            funcionario.Ativo = false;
            await _context.SaveChangesAsync();
            return new(true, "Funcionário desativado.");
        }

        await _dal.DeleteAsync(id);
        return new(true, "Excluído.");
    }

    public Task<RetornoDTO<bool>> AtivarAsync(int id)
        => AlterarStatus(id, true);

    public Task<RetornoDTO<bool>> DesativarAsync(int id)
        => AlterarStatus(id, false);

    private async Task<RetornoDTO<bool>> AlterarStatus(int id, bool ativo)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        var funcionario = await _dal.GetQuery(false)
            .FirstOrDefaultAsync(x => x.Id == id && x.EmpresaId == empresaId);

        if (funcionario == null)
            return new(false, "Não encontrado.");

        funcionario.Ativo = ativo;
        await _context.SaveChangesAsync();

        return new(true, "Status atualizado.");
    }
}