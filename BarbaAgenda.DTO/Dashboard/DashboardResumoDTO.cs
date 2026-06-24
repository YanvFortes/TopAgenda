namespace BarbaAgenda.DTO.Dashboard;

public class DashboardResumoDTO
{
    public decimal ReceitaTotal { get; set; }
    public int TotalAgendamentos { get; set; }
    public decimal TicketMedio { get; set; }
    public int TotalCancelados { get; set; }
    public int TotalNaoCompareceu { get; set; }
}
