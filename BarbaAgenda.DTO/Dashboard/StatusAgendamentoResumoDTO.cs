namespace BarbaAgenda.DTO.Dashboard;

public class StatusAgendamentoResumoDTO
{
    public int Finalizados { get; set; }
    public int Cancelados { get; set; }
    public int NaoCompareceu { get; set; }
    public int Pendentes { get; set; }
}
