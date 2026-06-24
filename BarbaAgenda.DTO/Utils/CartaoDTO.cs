namespace BarbaAgenda.DTO.Utils;

public class CartaoDTO
{
    public string NomeTitular { get; set; } = string.Empty;

    public string Numero { get; set; } = string.Empty;

    public string MesExpiracao { get; set; } = string.Empty;

    public string AnoExpiracao { get; set; } = string.Empty;

    public string Cvv { get; set; } = string.Empty;
}
