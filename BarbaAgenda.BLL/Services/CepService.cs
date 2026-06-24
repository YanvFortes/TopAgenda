using BarbaAgenda.BLL.Services.Interfaces;
using BarbaAgenda.DTO.Cep;
using BarbaAgenda.DTO.Cep;
using System.Text.Json;

namespace BarbaAgenda.BLL.Services;

public class CepService : ICepService
{
    private readonly HttpClient _httpClient;

    public CepService(HttpClient httpClient)
        => _httpClient = httpClient;

    public async Task<CepDTO?> BuscarAsync(string cep)
    {
        cep = new string(cep.Where(char.IsDigit).ToArray());

        if (cep.Length != 8)
            return null;

        try
        {
            var response = await _httpClient
                .GetAsync($"https://brasilapi.com.br/api/cep/v1/{cep}");

            if (!response.IsSuccessStatusCode)
                return null;

            var body = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<CepDTO>(body, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        catch
        {
            return null;
        }
    }
}