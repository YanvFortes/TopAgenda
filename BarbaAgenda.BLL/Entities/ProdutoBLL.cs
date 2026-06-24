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

public class ProdutoBLL : IProdutoBLL
{
    private readonly IProdutoDAL _dal;
    private readonly IUsuarioContexto _usuarioContexto;
    private readonly AgendaDbContext _context;
    private readonly IMapper _mapper;

    public ProdutoBLL(
        IProdutoDAL dal,
        IUsuarioContexto usuarioContexto,
        AgendaDbContext context,
        IMapper mapper)
    {
        _dal = dal;
        _usuarioContexto = usuarioContexto;
        _context = context;
        _mapper = mapper;
    }

    public async Task<PagedResultDTO<ProdutoDTO>> ObterPaginadoAsync(
        int page, int size, string? search)
    {
        if (page <= 0) page = 1;
        if (size <= 0) size = 10;

        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(new List<ProdutoDTO>(), 0, search ?? "");

        var query = _dal.GetQuery(true)
            .Where(x => x.EmpresaId == empresaId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var like = $"%{search.Trim()}%";
            query = query.Where(x =>
                EF.Functions.ILike(x.Nome, like) ||
                EF.Functions.ILike(x.CodigoInterno, like));
        }

        var total = await query.CountAsync();

        var itens = await query
            .OrderBy(x => x.Nome)
            .Skip((page - 1) * size)
            .Take(size)
            .ProjectTo<ProdutoDTO>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new(itens, total, search ?? "");
    }

    public async Task<List<ProdutoDTO>> ObterAtivosAsync()
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        return await _dal.GetQuery(true)
            .Where(x => x.EmpresaId == empresaId)
            .ProjectTo<ProdutoDTO>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<ProdutoDTO?> ObterPorIdAsync(int id)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        return await _dal.GetQuery(true)
            .Where(x => x.Id == id && x.EmpresaId == empresaId)
            .ProjectTo<ProdutoDTO>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<RetornoDTO<bool>> CriarAsync(ProdutoDTO dto)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        if (string.IsNullOrWhiteSpace(dto.Nome))
            return new(false, "Nome obrigatório.");

        if (dto.Custo < 0)
            return new(false, "Custo inválido.");

        var codigoDuplicado = await _dal.GetQuery(true)
            .AnyAsync(x =>
                x.EmpresaId == empresaId &&
                x.CodigoInterno == dto.CodigoInterno);

        if (codigoDuplicado)
            return new(false, "Código interno já existe.");

        dto.EmpresaId = empresaId.Value;
        dto.DataCriacao = DateTime.UtcNow;
        dto.QuantidadeEstoque = 0;

        await _dal.CreateAsync(dto);

        return new(true, "Produto criado.");
    }

    public async Task<RetornoDTO<bool>> EditarAsync(int id, ProdutoDTO dto)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        var produto = await _dal.GetQuery(false)
            .FirstOrDefaultAsync(x => x.Id == id && x.EmpresaId == empresaId);

        if (produto == null)
            return new(false, "Produto não encontrado.");

        produto.Nome = dto.Nome;
        produto.CodigoInterno = dto.CodigoInterno;
        produto.Custo = dto.Custo;

        await _context.SaveChangesAsync();

        return new(true, "Atualizado.");
    }

    public async Task<RetornoDTO<bool>> ExcluirAsync(int id)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        var produto = await _dal.GetQuery(false)
            .Include(x => x.Movimentacoes)
            .FirstOrDefaultAsync(x => x.Id == id && x.EmpresaId == empresaId);

        if (produto == null)
            return new(false, "Produto não encontrado.");

        if (produto.Movimentacoes?.Any() == true)
        {
            await _context.SaveChangesAsync();
            return new(true, "Produto desativado.");
        }

        await _dal.DeleteAsync(id);
        return new(true, "Produto excluído.");
    }
}