namespace BarbaAgenda.DTO.Entities;

public class EmpresaDTO
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;

    public string Endereco { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string Cep { get; set; } = string.Empty;

    public string? CustomerId { get; set; }

    public string Telefone { get; set; } = string.Empty;

    public DateTime DataCriacao { get; set; }
}
