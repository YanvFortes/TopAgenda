using BarbaAgenda.DTO.Enums;

namespace BarbaAgenda.DTO.Entities;

public class AssinaturaDTO
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }

    public int PlanoId { get; set; }

    public DateTime DataInicio { get; set; }

    public DateTime? DataFim { get; set; }

    public DateTime ProximaCobranca { get; set; }

    public StatusAssinatura Status { get; set; }

    public string? SubscriptionId { get; set; }

    public string? CustomerId { get; set; }
}
