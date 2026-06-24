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

public class ClienteBLL : IClienteBLL
{
    private readonly IClienteDAL _dal;
    private readonly IUsuarioContexto _usuarioContexto;
    private readonly IMapper _mapper;
    private readonly AgendaDbContext _context;

    public ClienteBLL(
        IClienteDAL dal,
        IUsuarioContexto usuarioContexto,
        IMapper mapper,
        AgendaDbContext context)
    {
        _dal = dal;
        _usuarioContexto = usuarioContexto;
        _mapper = mapper;
        _context = context;
    }

    public async Task<PagedResultDTO<ClienteDTO>> ObterPaginadoAsync(
        int page,
        int size,
        string? search)
    {
        if (page <= 0) page = 1;
        if (size <= 0) size = 10;

        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(new List<ClienteDTO>(), 0, search ?? "");

        var query = _dal.GetQuery(true)
            .Where(x => x.EmpresaId == empresaId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var like = $"%{search.Trim()}%";
            query = query.Where(x =>
                EF.Functions.ILike(x.Nome, like) ||
                EF.Functions.ILike(x.Telefone, like) ||
                EF.Functions.ILike(x.Email, like));
        }

        var total = await query.CountAsync();

        var itens = await query
            .OrderBy(x => x.Nome)
            .Skip((page - 1) * size)
            .Take(size)
            .ProjectTo<ClienteDTO>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new(itens, total, search ?? "");
    }

    public async Task<ClienteDTO?> ObterPorIdAsync(int id)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null) return null;

        return await _dal.GetQuery(true)
            .Where(x => x.Id == id && x.EmpresaId == empresaId)
            .ProjectTo<ClienteDTO>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<RetornoDTO<bool>> CriarAsync(ClienteDTO dto)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(false, "Empresa inválida.");

        if (string.IsNullOrWhiteSpace(dto.Nome))
            return new(false, "Nome é obrigatório.");

        if (string.IsNullOrWhiteSpace(dto.Telefone))
            return new(false, "Telefone é obrigatório.");

        var telefoneLimpo = dto.Telefone.Trim();

        var duplicado = await _dal.GetQuery(true)
            .AnyAsync(x =>
                x.EmpresaId == empresaId &&
                x.Telefone == telefoneLimpo);

        if (duplicado)
            return new(false, "Já existe cliente com esse telefone.");

        dto.EmpresaId = empresaId.Value;
        dto.Telefone = telefoneLimpo;
        dto.Email = dto.Email;
        dto.DataCriacao = DateTime.UtcNow;

        await _dal.CreateAsync(dto);

        return new(true, "Cliente criado.");
    }

    public async Task<RetornoDTO<bool>> EditarAsync(int id, ClienteDTO dto)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(false, "Empresa inválida.");

        var cliente = await _dal.GetQuery(false)
            .FirstOrDefaultAsync(x => x.Id == id && x.EmpresaId == empresaId);

        if (cliente == null)
            return new(false, "Cliente não encontrado.");

        if (string.IsNullOrWhiteSpace(dto.Nome))
            return new(false, "Nome é obrigatório.");

        if (string.IsNullOrWhiteSpace(dto.Telefone))
            return new(false, "Telefone é obrigatório.");

        cliente.Nome = dto.Nome.Trim();
        cliente.Telefone = dto.Telefone.Trim();
        cliente.Email = dto.Email;

        await _context.SaveChangesAsync();

        return new(true, "Cliente atualizado.");
    }

    public async Task<RetornoDTO<bool>> ExcluirAsync(int id)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(false, "Empresa inválida.");

        var cliente = await _dal.GetQuery(false)
            .Include(x => x.Agendamentos)
            .FirstOrDefaultAsync(x => x.Id == id && x.EmpresaId == empresaId);

        if (cliente == null)
            return new(false, "Cliente não encontrado.");

        if (cliente.Agendamentos != null && cliente.Agendamentos.Any())
            return new(false, "Cliente possui agendamentos vinculados.");

        await _dal.DeleteAsync(id);

        return new(true, "Cliente excluído.");
    }
}