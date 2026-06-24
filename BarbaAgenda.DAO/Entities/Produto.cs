namespace BarbaAgenda.DAO.Entities;

public partial class Produto
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }
    public Empresa? Empresa { get; set; }

    public string Nome { get; set; } = string.Empty;
    public string CodigoInterno { get; set; } = string.Empty;

    public decimal Custo { get; set; }

    public int QuantidadeEstoque { get; set; }

    public DateTime DataCriacao { get; set; }

    public ICollection<MovimentacaoEstoque>? Movimentacoes { get; set; }
}