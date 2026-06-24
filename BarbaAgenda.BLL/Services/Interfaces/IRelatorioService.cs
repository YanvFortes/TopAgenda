namespace BarbaAgenda.BLL.Services.Interfaces;

public interface IRelatorioService
{
    Task<byte[]> GerarPdfAsync(string html);
}