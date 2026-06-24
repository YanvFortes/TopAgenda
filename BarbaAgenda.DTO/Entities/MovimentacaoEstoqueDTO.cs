using BarbaAgenda.DTO.Enums;

namespace BarbaAgenda.DTO.Entities;

public class MovimentacaoEstoqueDTO
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }
    public int ProdutoId { get; set; }

    public TipoMovimentacao Tipo { get; set; }

    public int Quantidade { get; set; }

    public string Observacao { get; set; } = string.Empty;

    public DateTime DataMovimentacao { get; set; }
}
