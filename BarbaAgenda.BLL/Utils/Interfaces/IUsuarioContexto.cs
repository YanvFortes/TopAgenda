namespace BarbaAgenda.BLL.Utils.Interfaces;

public interface IUsuarioContexto
{
    string? ObterAspNetUserId();
    Task<int?> ObterUsuarioIdAsync();
    int? ObterEmpresaId();
}
