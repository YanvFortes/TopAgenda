using BarbaAgenda.BLL.Utils.Interfaces;

using Microsoft.AspNetCore.Http;

namespace BarbaAgenda.BLL.Utils;

public class TokenContexto : ITokenContexto
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TokenContexto(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? ObterToken()
    {
        var header = _httpContextAccessor
            .HttpContext?
            .Request
            .Headers["Authorization"]
            .FirstOrDefault();

        return header?.Replace("Bearer ", "");
    }

    public string? ObterClaim(string nome)
    {
        return _httpContextAccessor
            .HttpContext?
            .User?
            .Claims
            .FirstOrDefault(c => c.Type == nome)?.Value;
    }
}