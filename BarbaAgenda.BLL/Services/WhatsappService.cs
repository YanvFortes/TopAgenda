using BarbaAgenda.BLL.Services.Interfaces;
using BarbaAgenda.DTO.Whatsapp.Message;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Text.Json;

namespace BarbaAgenda.BLL.Services;

public class WhatsappService : IWhatsappService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;

    private static string? _tokenCache;
    private static DateTime _tokenExpiracao = DateTime.MinValue;
    private static readonly SemaphoreSlim _lock = new(1, 1);

    public WhatsappService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _config = config;
    }

    private async Task<string> ObterTokenAsync()
    {
        if (!string.IsNullOrWhiteSpace(_tokenCache) && DateTime.UtcNow < _tokenExpiracao)
            return _tokenCache!;

        await _lock.WaitAsync();
        try
        {
            if (!string.IsNullOrWhiteSpace(_tokenCache) && DateTime.UtcNow < _tokenExpiracao)
                return _tokenCache!;

            var appId = _config["Whatsapp:AppId"];
            var appSecret = _config["Whatsapp:AppSecret"];
            var tokenAtual = _config["Whatsapp:AccessToken"];

            var url = $"https://graph.facebook.com/oauth/access_token" +
                      $"?grant_type=fb_exchange_token" +
                      $"&client_id={appId}" +
                      $"&client_secret={appSecret}" +
                      $"&fb_exchange_token={tokenAtual}";

            var response = await _httpClient.GetAsync(url);
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Erro ao renovar token WhatsApp: {body}");

            var json = JsonDocument.Parse(body);
            var token = json.RootElement.GetProperty("access_token").GetString()!;

            _tokenCache = token;
            _tokenExpiracao = DateTime.UtcNow.AddDays(55);

            return _tokenCache;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task RenovarTokenAsync()
    {
        await _lock.WaitAsync();
        try
        {
            _tokenCache = null;
            _tokenExpiracao = DateTime.MinValue;
        }
        finally
        {
            _lock.Release();
        }

        await ObterTokenAsync();
    }

    public async Task EnviarTemplateAsync(SendTemplateRequestDTO request)
    {
        var version = _config["Whatsapp:ApiVersion"];
        var phoneId = _config["Whatsapp:PhoneNumberId"];
        var token = await ObterTokenAsync();
        var url = $"https://graph.facebook.com/{version}/{phoneId}/messages";

        var http = new HttpRequestMessage(HttpMethod.Post, url);
        http.Headers.Add("Authorization", $"Bearer {token}");
        http.Content = new StringContent(
            JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(http);
        var body = await response.Content.ReadAsStringAsync();

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            await RenovarTokenAsync();
            token = await ObterTokenAsync();

            http = new HttpRequestMessage(HttpMethod.Post, url);
            http.Headers.Add("Authorization", $"Bearer {token}");
            http.Content = new StringContent(
                JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

            response = await _httpClient.SendAsync(http);
            body = await response.Content.ReadAsStringAsync();
        }

        if (!response.IsSuccessStatusCode)
            throw new Exception($"WhatsApp API error: {body}");
    }
}