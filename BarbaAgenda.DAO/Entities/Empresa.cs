namespace BarbaAgenda.DAO.Entities;

public partial class Empresa
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;

    public string Endereco { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string Cep { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;

    public string? CustomerId { get; set; }

    public DateTime DataCriacao { get; set; }

    public Assinatura? Assinatura { get; set; }

    public ICollection<Usuario>? Usuarios { get; set; }
    public ICollection<Funcionario>? Funcionarios { get; set; }
    public ICollection<Servico>? Servicos { get; set; }
    public ICollection<Cliente>? Clientes { get; set; }
    public ICollection<Agendamento>? Agendamentos { get; set; }
    public ICollection<Produto>? Produtos { get; set; }
}
