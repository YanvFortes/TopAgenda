using BarbaAgenda.DTO.Enums;

namespace BarbaAgenda.DAO.Entities;

public partial class MovimentacaoEstoque
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }
    public Empresa? Empresa { get; set; }

    public int ProdutoId { get; set; }
    public Produto? Produto { get; set; }

    public TipoMovimentacao Tipo { get; set; }

    public int Quantidade { get; set; }

    public string Observacao { get; set; } = string.Empty;

    public DateTime DataMovimentacao { get; set; }
}
