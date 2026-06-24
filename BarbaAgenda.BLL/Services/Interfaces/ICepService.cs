using BarbaAgenda.DTO.Cep;

namespace BarbaAgenda.BLL.Services.Interfaces;

public interface ICepService
{
    Task<CepDTO?> BuscarAsync(string cep);
}
