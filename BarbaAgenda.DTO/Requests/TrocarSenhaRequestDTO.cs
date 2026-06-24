namespace BarbaAgenda.DTO.Requests;

public class TrocarSenhaRequestDTO
{
    public string SenhaAtual { get; set; } = string.Empty;

    public string NovaSenha { get; set; } = string.Empty;
}
