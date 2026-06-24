namespace BarbaAgenda.DTO.Entities;

public class ProdutoDTO
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }

    public string Nome { get; set; } = string.Empty;
    public string CodigoInterno { get; set; } = string.Empty;

    public decimal Custo { get; set; }

    public int QuantidadeEstoque { get; set; }

    public DateTime DataCriacao { get; set; }
}
