using AutoMapper;
using AutoMapper.QueryableExtensions;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DAO.Context;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.BLL.Entities;

public class ServicoBLL : IServicoBLL
{
    private readonly IServicoDAL _dal;
    private readonly IUsuarioContexto _usuarioContexto;
    private readonly IPlanoUtils _planoUtils;
    private readonly IMapper _mapper;
    private readonly AgendaDbContext _context;

    public ServicoBLL(
        IServicoDAL dal,
        IUsuarioContexto usuarioContexto,
        IPlanoUtils planoUtils,
        IMapper mapper,
        AgendaDbContext context)
    {
        _dal = dal;
        _usuarioContexto = usuarioContexto;
        _planoUtils = planoUtils;
        _mapper = mapper;
        _context = context;
    }


    public async Task<PagedResultDTO<ServicoDTO>> ObterPaginadoAsync(
        int page,
        int size,
        string? search)
    {
        if (page <= 0) page = 1;
        if (size <= 0) size = 10;

        var empresaId = _usuarioContexto.ObterEmpresaId();   
        if (empresaId == null)
            return new(new List<ServicoDTO>(), 0, search ?? "");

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
            .ProjectTo<ServicoDTO>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new(itens, total, search ?? "");
    }

    public async Task<ServicoDTO?> ObterPorIdAsync(int id)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null) return null;

        return await _dal.GetQuery(true)
            .Where(x => x.Id == id && x.EmpresaId == empresaId)
            .ProjectTo<ServicoDTO>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<RetornoDTO<bool>> CriarAsync(ServicoDTO dto)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(false, "Empresa inválida.");

        if (dto.Preco <= 0)
            return new(false, "Preço inválido.");

        if (dto.DuracaoMinutos <= 0)
            return new(false, "Duração inválida.");

        var nomeDuplicado = await _dal.GetQuery(true)
            .AnyAsync(x =>
                x.EmpresaId == empresaId &&
                x.Nome.ToLower() == dto.Nome.ToLower());

        if (nomeDuplicado)
            return new(false, "Já existe um serviço com esse nome.");

        dto.EmpresaId = empresaId.Value;
        dto.DataCriacao = DateTime.UtcNow;
        dto.Ativo = true;

        var validacao = await _planoUtils.PodeCriarServicoAsync(empresaId.Value);

        if (!validacao.Conteudo)
            return validacao;

        await _dal.CreateAsync(dto);

        return new(true, "Serviço criado.");
    }


    public async Task<RetornoDTO<bool>> EditarAsync(int id, ServicoDTO dto)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(false, "Empresa inválida.");

        var servico = await _dal.GetQuery(false)
            .FirstOrDefaultAsync(x => x.Id == id && x.EmpresaId == empresaId);

        if (servico == null)
            return new(false, "Serviço não encontrado.");

        if (dto.Preco <= 0)
            return new(false, "Preço inválido.");

        if (dto.DuracaoMinutos <= 0)
            return new(false, "Duração inválida.");

        servico.Nome = dto.Nome;
        servico.Preco = dto.Preco;
        servico.DuracaoMinutos = dto.DuracaoMinutos;
        servico.Ativo = dto.Ativo;

        await _context.SaveChangesAsync();

        return new(true, "Serviço atualizado.");
    }


    public async Task<RetornoDTO<bool>> ExcluirAsync(int id)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(false, "Empresa inválida.");

        var servico = await _dal.GetQuery(false)
            .Include(x => x.Agendamentos)
            .FirstOrDefaultAsync(x => x.Id == id && x.EmpresaId == empresaId);

        if (servico == null)
            return new(false, "Serviço não encontrado.");

        if (servico.Agendamentos != null && servico.Agendamentos.Any())
        {
            servico.Ativo = false;
            await _context.SaveChangesAsync();
            return new(true, "Serviço desativado (possui agendamentos).");
        }

        await _dal.DeleteAsync(id);

        return new(true, "Serviço excluído.");
    }
}