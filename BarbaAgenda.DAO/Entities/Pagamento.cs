using BarbaAgenda.DTO.Enums;

namespace BarbaAgenda.DAO.Entities;

public partial class Pagamento
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }

    public int PlanoId { get; set; }

    public string SubscriptionId { get; set; } = string.Empty;

    public decimal Valor { get; set; }

    public DateTime DataCriacao { get; set; }

    public DateTime DataPagamento { get; set; }

    public MetodoPagamento Metodo { get; set; }

    public StatusPagamento Status { get; set; }

    public string PaymentId { get; set; } = string.Empty;
}
