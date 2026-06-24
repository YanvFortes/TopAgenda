using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DAL.Entities.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BarbaAgenda.BLL.Utils;

public class UsuarioContexto : IUsuarioContexto
{
    private readonly ITokenContexto _tokenContexto;
    private readonly IUsuarioDAL _usuarioDAL;

    public UsuarioContexto(
        ITokenContexto tokenContexto,
        IUsuarioDAL usuarioDAL)
    {
        _tokenContexto = tokenContexto;
        _usuarioDAL = usuarioDAL;
    }

    public string? ObterAspNetUserId()
        => _tokenContexto.ObterClaim(ClaimTypes.NameIdentifier);

    public async Task<int?> ObterUsuarioIdAsync()
    {
        var aspId = ObterAspNetUserId();

        if (string.IsNullOrWhiteSpace(aspId))
            return null;

        return await _usuarioDAL.GetQuery()
            .Where(u => u.AspNetUserId == aspId)
            .Select(u => u.Id)
            .FirstOrDefaultAsync();
    }

    public int? ObterEmpresaId()
    {
        var claim = _tokenContexto.ObterClaim("empresaId");

        if (int.TryParse(claim, out var empresaId))
            return empresaId;

        return null;
    }
}