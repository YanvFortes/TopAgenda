using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Utils;
using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DAO;
using BarbaAgenda.DAO.Context;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Requests;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BarbaAgenda.BLL.Entities;

public class AutenticacaoBLL : IAutenticacaoBLL
{
    private readonly IUsuarioDAL _usuarioDAL;
    private readonly IEmpresaDAL _empresaDAL;
    private readonly IEmailUtils _emailService;
    private readonly IAssinaturaBLL _assinaturaBLL;
    private readonly AgendaDbContext _context;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _configuration;

    public AutenticacaoBLL(
        IUsuarioDAL usuarioDAL,
        IEmpresaDAL empresaDAL,
        IAssinaturaBLL assinaturaBLL,
        AgendaDbContext context,
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration,
        IEmailUtils emailService)
    {
        _usuarioDAL = usuarioDAL;
        _empresaDAL = empresaDAL;
        _assinaturaBLL = assinaturaBLL;
        _context = context;
        _signInManager = signInManager;
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
        _emailService = emailService;
    }

    public async Task<RetornoDTO<string>> Login(AutenticacaoDTO entrada)
    {
        try
        {
            var email = entrada.Usuario.Trim().ToLowerInvariant();

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return RetornoDTO<string>.Fail("Usuário não encontrado.");

            var result = await _signInManager
                .CheckPasswordSignInAsync(user, entrada.Senha, false);

            if (!result.Succeeded)
                return RetornoDTO<string>.Fail("Credenciais inválidas.");

            var usuario = await _usuarioDAL
                .GetQuery(true)
                .Where(x => x.Email == email)
                .Select(x => new
                {
                    x.Id,
                    x.TipoUsuario.Descricao,
                    x.EmpresaId
                })
                .FirstOrDefaultAsync();

            if (usuario == null)
                return RetornoDTO<string>.Fail("Usuário não encontrado no cadastro.");

            var jwt = GenerateJwtToken(user, usuario.Descricao, usuario.EmpresaId);

            return new RetornoDTO<string>(jwt, "ok");
        }
        catch (Exception ex)
        {
            return RetornoDTO<string>.Fail(ex.Message);
        }
    }

    public async Task<RetornoDTO<string>> RegisterAsync(RegisterRequestDTO dto)
    {
        var strategy = _context.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var email = dto.Email.Trim().ToLowerInvariant();

                if (await _userManager.FindByEmailAsync(email) != null)
                    return RetornoDTO<string>.Fail("E-mail já cadastrado.");

                var telefone = new string(dto.Telefone.Where(char.IsDigit).ToArray());
                var cpf = new string(dto.Cpf.Where(char.IsDigit).ToArray());

                var empresa = await _empresaDAL.CreateAsync(new EmpresaDTO
                {
                    Nome = dto.NomeEmpresa,
                    Cnpj = dto.Cnpj,
                    Cep = dto.Cep,
                    Cidade = dto.Cidade,
                    Estado = dto.Estado,
                    Endereco = dto.Endereco,
                    Telefone = dto.Telefone,
                    DataCriacao = DateTime.UtcNow,
                    Slug = SlugHelper.GerarSlug(dto.NomeEmpresa)
                });

                var identityUser = new ApplicationUser
                {
                    UserName = email,
                    Email = email
                };

                var result = await _userManager.CreateAsync(identityUser, dto.Senha);

                if (!result.Succeeded)
                    return RetornoDTO<string>.Fail(
                        string.Join(" | ", result.Errors.Select(e => e.Description)));

                const string roleName = "usuario";

                if (!await _roleManager.RoleExistsAsync(roleName))
                    await _roleManager.CreateAsync(new IdentityRole(roleName));

                await _userManager.AddToRoleAsync(identityUser, roleName);

                await _usuarioDAL.CreateAsync(new UsuarioDTO
                {
                    Nome = dto.Nome,
                    Email = email,
                    Telefone = telefone,
                    CPF = cpf,
                    TipoUsuarioId = 2,
                    EmpresaId = empresa.Id,
                    AspNetUserId = identityUser.Id,
                    DataCriacao = DateTime.UtcNow,
                });

                await _emailService.EnviarConfirmacaoCadastroAsync(
                    email,
                    dto.Nome,
                    $"{_configuration["FrontEnd:Url"]}/login"
                );

                await _assinaturaBLL.CriarAssinaturaInicialAsync(empresa.Id);

                await transaction.CommitAsync();

                return await Login(new AutenticacaoDTO
                {
                    Usuario = email,
                    Senha = dto.Senha
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return RetornoDTO<string>.Fail(ex.Message);
            }
        });
    }

    public async Task<RetornoDTO<bool>> EsqueciSenhaAsync(string email)
    {
        try
        {
            email = email.Trim().ToLowerInvariant();

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
                return new RetornoDTO<bool>(true, "Se o email existir, enviaremos instruções.");

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var encodedToken = Uri.EscapeDataString(token);

            var urlFront = _configuration["FrontEnd:Url"];

            var link = $"{urlFront}/resetar-senha?email={email}&token={encodedToken}";

            var usuario = await _usuarioDAL
                .GetQuery(true)
                .Where(x => x.Email == email)
                .Select(x => new { x.Nome })
                .FirstOrDefaultAsync();

            await _emailService.EnviarResetSenhaAsync(
                email,
                usuario?.Nome ?? "Usuário",
                link
            );

            return new RetornoDTO<bool>(true, "Se o email existir, enviaremos instruções.");
        }
        catch (Exception ex)
        {
            return RetornoDTO<bool>.Fail(ex.Message);
        }
    }

    public async Task<RetornoDTO<bool>> ResetarSenhaAsync(
    string email,
    string token,
    string novaSenha)
    {
        try
        {
            email = email.Trim().ToLowerInvariant();

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
                return RetornoDTO<bool>.Fail("Usuário inválido.");

            var decodedToken = Uri.UnescapeDataString(token);

            var result = await _userManager.ResetPasswordAsync(
                user,
                decodedToken,
                novaSenha
            );

            if (!result.Succeeded)
                return RetornoDTO<bool>.Fail(
                    string.Join(" | ", result.Errors.Select(e => e.Description)));

            return new RetornoDTO<bool>(true, "Senha redefinida com sucesso.");
        }
        catch (Exception ex)
        {
            return RetornoDTO<bool>.Fail(ex.Message);
        }
    }

    public async Task<RetornoDTO<bool>> TrocarSenhaAsync(
    string userId,
    TrocarSenhaRequestDTO dto)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return RetornoDTO<bool>.Fail("Usuário não encontrado.");

            var result = await _userManager.ChangePasswordAsync(
                user,
                dto.SenhaAtual,
                dto.NovaSenha
            );

            if (!result.Succeeded)
            {
                return RetornoDTO<bool>.Fail(
                    string.Join(" | ", result.Errors.Select(e => e.Description)));
            }

            return new RetornoDTO<bool>(true, "Senha alterada com sucesso.");
        }
        catch (Exception ex)
        {
            return RetornoDTO<bool>.Fail(ex.Message);
        }
    }

    private string GenerateJwtToken(
        IdentityUser user,
        string role,
        int empresaId)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim(ClaimTypes.Role, role),
            new Claim("empresaId", empresaId.ToString())
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["AuthToken:ChaveSecreta"]!));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["AuthToken:Issuer"],
            audience: _configuration["AuthToken:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                int.Parse(_configuration["AuthToken:TokenExpiration"]!)),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}