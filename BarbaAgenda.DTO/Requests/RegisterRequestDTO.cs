using System.ComponentModel.DataAnnotations;

namespace BarbaAgenda.DTO.Requests
{
    public class RegisterRequestDTO
    {
        [Required]
        [MaxLength(200)]
        public string NomeEmpresa { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Endereco { get; set; } = string.Empty;

        [Required]
        [MaxLength(80)]
        public string Cidade { get; set; } = string.Empty;

        [Required]
        [MaxLength(2)]
        public string Estado { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Cep { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Cnpj { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        [MaxLength(100)]
        public string Senha { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Telefone { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "CPF deve conter 11 dígitos numéricos.")]
        public string Cpf { get; set; } = string.Empty;
    }
}