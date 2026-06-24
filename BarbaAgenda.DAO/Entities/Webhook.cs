namespace BarbaAgenda.DAO.Entities;

public partial class Webhook
{
    public int Id { get; set; }

    public string Evento { get; set; } = string.Empty;

    public string? PaymentId { get; set; }

    public string? SubscriptionId { get; set; }

    public decimal? Valor { get; set; }

    public string Payload { get; set; } = string.Empty;

    public DateTime DataCriacao { get; set; }
}