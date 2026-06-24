using System.ComponentModel.DataAnnotations;

namespace BarbaAgenda.DTO.Requests;

public class UsuarioEditarRequestDTO
{
    [Required]
    public int Id { get; set; }
    [Required(ErrorMessage = "Nome é obrigatório.")]
    [MaxLength(200)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Senha é obrigatória.")]
    [MinLength(6, ErrorMessage = "Senha deve ter no mínimo 6 caracteres.")]
    public string Senha { get; set; } = string.Empty;

    [Required(ErrorMessage = "CPF é obrigatório.")]
    [MaxLength(14)]
    public string CPF { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefone é obrigatório.")]
    [MaxLength(20)]
    public string Telefone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tipo de usuário é obrigatório.")]
    [Range(1, int.MaxValue, ErrorMessage = "Tipo de usuário inválido.")]
    public int TipoUsuarioId { get; set; }

    [Required(ErrorMessage = "Nome da empresa é obrigatório.")]
    [MaxLength(200)]
    public string NomeEmpresa { get; set; } = string.Empty;

    [Required(ErrorMessage = "CNPJ é obrigatório.")]
    [MaxLength(18)]
    public string Cnpj { get; set; } = string.Empty;

    [Required]
    public string Endereco { get; set; } = string.Empty;

    [Required]
    public string Cidade { get; set; } = string.Empty;

    [Required]
    [MaxLength(2)]
    public string Estado { get; set; } = string.Empty;

    [Required]
    public string Cep { get; set; } = string.Empty;

    [Required]
    public string TelefoneEmpresa { get; set; } = string.Empty;
}
