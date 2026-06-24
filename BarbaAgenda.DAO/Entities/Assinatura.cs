using BarbaAgenda.DTO.Enums;

namespace BarbaAgenda.DAO.Entities;

public class Assinatura
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }
    public Empresa Empresa { get; set; } = null!;

    public int PlanoId { get; set; }
    public Plano Plano { get; set; } = null!;

    public DateTime DataInicio { get; set; }

    public DateTime? DataFim { get; set; }

    public DateTime ProximaCobranca { get; set; }

    public StatusAssinatura Status { get; set; }

    public string? SubscriptionId { get; set; }

    public string? CustomerId { get; set; }
}
