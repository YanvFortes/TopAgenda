using Microsoft.AspNetCore.Http;

namespace BarbaAgenda.BLL.Utils.Interfaces;

public interface IArquivoHelper
{
    Task<string?> SalvarAsync(
        IFormFile file,
        string pasta,
        int empresaId,
        string? arquivoAntigo = null);
}