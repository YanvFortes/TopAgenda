using AutoMapper;
using AutoMapper.QueryableExtensions;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Utils;
using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DAO;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Requests;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.BLL.Entities;

public class UsuarioBLL : IUsuarioBLL
{
    private readonly IUsuarioDAL _dal;
    private readonly IUsuarioContexto _usuarioContexto;
    private readonly IEmpresaDAL _empresaDAL;
    private readonly IMapper _mapper;
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public UsuarioBLL(
        IUsuarioDAL dal,
        IUsuarioContexto usuarioContexto,
        IMapper mapper,
        UserManager<ApplicationUser> userManager,
        IEmpresaDAL empresaDAL,
        ApplicationDbContext context)
    {
        _dal = dal;
        _usuarioContexto = usuarioContexto;
        _mapper = mapper;
        _userManager = userManager;
        _empresaDAL = empresaDAL;
        _context = context;
    }

    public async Task<PagedResultDTO<UsuarioDTO>> ObterPaginadoAsync(
        int page,
        int size,
        string? search)
    {
        if (page <= 0) page = 1;
        if (size <= 0) size = 10;

        var usuarioId = await _usuarioContexto.ObterUsuarioIdAsync();
        if (usuarioId == null)
            return new(new List<UsuarioDTO>(), 0, search ?? "");

        var usuarioLogado = await _dal
            .GetQuery(true)
            .Where(x => x.Id == usuarioId)
            .Select(x => new { x.Id, x.TipoUsuarioId })
            .FirstOrDefaultAsync();

        if (usuarioLogado == null)
            return new(new List<UsuarioDTO>(), 0, search ?? "");

        var isAdmin = usuarioLogado.TipoUsuarioId == 1;

        var query = _dal.GetQuery(true);

        if (!isAdmin)
            query = query.Where(x => x.Id == usuarioId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var like = $"%{search.Trim()}%";
            query = query.Where(x =>
                EF.Functions.ILike(x.Nome, like) ||
                EF.Functions.ILike(x.Email, like));
        }

        var total = await query.CountAsync();

        var itens = await query
            .OrderBy(x => x.Nome)
            .Skip((page - 1) * size)
            .Take(size)
            .ProjectTo<UsuarioDTO>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new(itens, total, search ?? "");
    }

    public async Task<UsuarioDTO?> ObterPorIdAsync(int id)
    {
        return await _dal.GetQuery(true)
            .Where(x => x.Id == id)
            .ProjectTo<UsuarioDTO>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<RetornoDTO<bool>> CriarAsync(UsuarioCriarRequestDTO dto)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            if (await _userManager.FindByEmailAsync(email) != null)
                return new(false, "E-mail já cadastrado.");

            var telefoneUsuario = new string(dto.Telefone.Where(char.IsDigit).ToArray());
            var cpf = new string(dto.CPF.Where(char.IsDigit).ToArray());
            var telefoneEmpresa = new string(dto.TelefoneEmpresa.Where(char.IsDigit).ToArray());
            var cnpj = new string(dto.Cnpj.Where(char.IsDigit).ToArray());

            var empresa = await _empresaDAL.CreateAsync(new EmpresaDTO
            {
                Nome = dto.NomeEmpresa,
                Cnpj = cnpj,
                Endereco = dto.Endereco,
                Cidade = dto.Cidade,
                Estado = dto.Estado,
                Cep = dto.Cep,
                Telefone = telefoneEmpresa,
                Slug = SlugHelper.GerarSlug(dto.NomeEmpresa),
                DataCriacao = DateTime.UtcNow
            });

            var identityUser = new ApplicationUser
            {
                UserName = email,
                Email = email
            };

            var result = await _userManager.CreateAsync(identityUser, dto.Senha);

            if (!result.Succeeded)
                return new(false,
                    string.Join(" | ", result.Errors.Select(e => e.Description)));

            var userDb = await _userManager.FindByEmailAsync(email);

            await _dal.CreateAsync(new UsuarioDTO
            {
                Nome = dto.Nome,
                Email = email,
                CPF = cpf,
                Telefone = telefoneUsuario,
                TipoUsuarioId = dto.TipoUsuarioId,
                EmpresaId = empresa.Id,
                AspNetUserId = userDb.Id,
                DataCriacao = DateTime.UtcNow
            });

            await transaction.CommitAsync();

            return new(true, "Usuário e empresa criados com sucesso.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return new(false, ex.Message);
        }
    }

    public async Task<RetornoDTO<bool>> AtualizarAsync(UsuarioEditarRequestDTO dto)
    {
        var usuario = await _dal.GetByIdAsync(dto.Id);
        if (usuario == null)
            return new(false, "Usuário não encontrado.");

        usuario.Nome = dto.Nome;
        usuario.Email = dto.Email.Trim().ToLowerInvariant();
        usuario.TipoUsuarioId = dto.TipoUsuarioId;
        usuario.DataEdicao = DateTime.UtcNow;

        await _dal.EditAsync(dto.Id, usuario);

        return new(true, "Usuário atualizado.");
    }

    public async Task<RetornoDTO<bool>> ExcluirAsync(int id)
    {
        var usuario = await _dal.GetByIdAsync(id);
        if (usuario == null)
            return new(false, "Usuário não encontrado.");

        var identityUser = await _userManager.FindByIdAsync(usuario.AspNetUserId);
        if (identityUser != null)
            await _userManager.DeleteAsync(identityUser);

        await _dal.DeleteAsync(id);

        return new(true, "Usuário excluído.");
    }
}
