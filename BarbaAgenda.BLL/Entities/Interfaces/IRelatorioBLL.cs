namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IRelatorioBLL
{
    Task<byte[]> GerarRelatorioFaturamentoAsync(DateTime inicio, DateTime fim);
    Task<byte[]> GerarRelatorioComissoesAsync(DateTime inicio, DateTime fim);
    Task<byte[]> GerarRelatorioAgendamentosAsync(DateTime inicio, DateTime fim);
}
