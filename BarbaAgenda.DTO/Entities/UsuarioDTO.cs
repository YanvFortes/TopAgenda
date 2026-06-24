namespace BarbaAgenda.DTO.Entities;

public class UsuarioDTO
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string CPF { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;

    public string AspNetUserId { get; set; } = string.Empty;
    public int TipoUsuarioId { get; set; }
    public int EmpresaId { get; set; }

    public DateTime DataCriacao { get; set; }
    public DateTime? DataEdicao { get; set; }
}
