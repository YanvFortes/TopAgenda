using BarbaAgenda.BLL.Config;
using BarbaAgenda.BLL.Services.Interfaces;
using BarbaAgenda.DTO.Asaas.Customer;
using BarbaAgenda.DTO.Asaas.Erros;
using BarbaAgenda.DTO.Asaas.Payment;
using BarbaAgenda.DTO.Asaas.Subscription;
using System.Text;
using System.Text.Json;

namespace BarbaAgenda.BLL.Services;

public class AsaasService : IAsaasService
{
    private readonly HttpClient _httpClient;

    private readonly string _apiKey;
    private readonly string _baseUrl;

    private static readonly JsonSerializerOptions Opt = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public AsaasService(HttpClient httpClient)
    {
        _httpClient = httpClient;

        _apiKey = Configuracao.CredencialAsaas;
        _baseUrl = Configuracao.UrlAsaas;
    }

    #region Autenticação

    private void AddAuthHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("User-Agent", "BarbaAgenda");
        request.Headers.Add("access_token", _apiKey);
    }

    public async Task<bool> TestarAutenticacaoAsync()
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"{_baseUrl}/customers"
        );

        request.Headers.Add("Content-Type", "application/json");

        AddAuthHeaders(request);

        var response = await _httpClient.SendAsync(request);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            return false;

        response.EnsureSuccessStatusCode();

        return true;
    }

    #endregion

    #region Clientes

    public async Task<CustomerResponseDTO> CriarClienteAsync(CustomerCreateRequestDTO entrada)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/customers");

        AddAuthHeaders(request);

        var json = JsonSerializer.Serialize(entrada);

        request.Content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<CustomerResponseDTO>(body, Opt);

        if (result == null)
            throw new Exception("Erro ao desserializar resposta do Asaas (create customer).");

        return result;
    }

    public async Task<CustomerListResponseDTO> ListarClientesAsync(int offset = 0, int limit = 50)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"{_baseUrl}/customers?offset={offset}&limit={limit}"
        );

        AddAuthHeaders(request);

        var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<CustomerListResponseDTO>(body, Opt);

        if (result == null)
            throw new Exception("Erro ao desserializar resposta do Asaas (list customers).");

        return result;
    }

    public async Task<CustomerResponseDTO> ObterClienteAsync(string id)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/customers/{id}");

        AddAuthHeaders(request);

        var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<CustomerResponseDTO>(body, Opt);

        if (result == null)
            throw new Exception("Erro ao desserializar resposta do Asaas (get customer).");

        return result;
    }

    public async Task<CustomerResponseDTO> AtualizarClienteAsync(string id, CustomerCreateRequestDTO entrada)
    {
        var request = new HttpRequestMessage(HttpMethod.Put, $"{_baseUrl}/customers/{id}");

        AddAuthHeaders(request);

        var json = JsonSerializer.Serialize(entrada);

        request.Content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<CustomerResponseDTO>(body, Opt);

        if (result == null)
            throw new Exception("Erro ao desserializar resposta do Asaas (update customer).");

        return result;
    }

    public async Task<DeleteResponseDTO> RemoverClienteAsync(string id)
    {
        var request = new HttpRequestMessage(HttpMethod.Delete, $"{_baseUrl}/customers/{id}");

        AddAuthHeaders(request);

        var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<DeleteResponseDTO>(body, Opt);

        if (result == null)
            throw new Exception("Erro ao desserializar resposta do Asaas (delete customer).");

        return result;
    }

    #endregion

    #region Assinaturas

    public async Task<SubscriptionResponseDTO> CriarAssinaturaAsync(SubscriptionCreateRequestDTO entrada)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/subscriptions");

        AddAuthHeaders(request);

        var json = JsonSerializer.Serialize(entrada);

        request.Content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<SubscriptionResponseDTO>(body, Opt);

        if (result == null)
            throw new Exception("Erro ao desserializar resposta do Asaas (create subscription).");

        return result;
    }

    public async Task<SubscriptionListResponseDTO> ListarAssinaturasAsync(int offset = 0, int limit = 50)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"{_baseUrl}/subscriptions?offset={offset}&limit={limit}"
        );

        AddAuthHeaders(request);

        var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<SubscriptionListResponseDTO>(body, Opt);

        if (result == null)
            throw new Exception("Erro ao desserializar resposta do Asaas (list subscriptions).");

        return result;
    }

    public async Task<SubscriptionResponseDTO> CriarAssinaturaCartaoAsync(
        SubscriptionCreditCardCreateRequestDTO entrada)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/subscriptions");

        AddAuthHeaders(request);

        var json = JsonSerializer.Serialize(entrada);

        request.Content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(request);

        var body = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            try
            {
                var error = JsonSerializer.Deserialize<AsaasErrorResponseDTO>(body, Opt);

                if (error?.Errors?.Any() == true)
                {
                    var message = string.Join(" | ",
                        error.Errors.Select(x => $"{x.Code}: {x.Description}"));

                    throw new Exception($"Erro Asaas ao criar assinatura: {message}");
                }
            }
            catch
            {
                throw new Exception($"Erro Asaas ao criar assinatura: {body}");
            }

            throw new Exception($"Erro Asaas ao criar assinatura: {body}");
        }

        var result = JsonSerializer.Deserialize<SubscriptionResponseDTO>(body, Opt);

        if (result == null)
            throw new Exception("Erro ao desserializar resposta do Asaas (create subscription credit card).");

        return result;
    }

    public async Task<SubscriptionResponseDTO> ObterAssinaturaAsync(string id)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"{_baseUrl}/subscriptions/{id}"
        );

        AddAuthHeaders(request);

        var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<SubscriptionResponseDTO>(body, Opt);

        if (result == null)
            throw new Exception("Erro ao desserializar assinatura.");

        return result;
    }

    public async Task<SubscriptionResponseDTO> AtualizarAssinaturaAsync(string id, SubscriptionUpdateRequestDTO entrada)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Put,
            $"{_baseUrl}/subscriptions/{id}"
        );

        AddAuthHeaders(request);

        var json = JsonSerializer.Serialize(entrada);

        request.Content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<SubscriptionResponseDTO>(body, Opt);

        if (result == null)
            throw new Exception("Erro ao atualizar assinatura.");

        return result;
    }

    public async Task<SubscriptionDeleteResponseDTO> RemoverAssinaturaAsync(string id)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Delete,
            $"{_baseUrl}/subscriptions/{id}"
        );

        AddAuthHeaders(request);

        var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<SubscriptionDeleteResponseDTO>(body, Opt);

        if (result == null)
            throw new Exception("Erro ao remover assinatura.");

        return result;
    }

    public async Task AtualizarCartaoAssinaturaAsync(string subscriptionId, SubscriptionUpdateCreditCardRequestDTO entrada)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Put,
            $"{_baseUrl}/subscriptions/{subscriptionId}/creditCard"
        );

        AddAuthHeaders(request);

        var json = JsonSerializer.Serialize(entrada);

        request.Content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();
    }

    public async Task<SubscriptionPaymentsListResponseDTO> ListarCobrancasAssinaturaAsync(string subscriptionId)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"{_baseUrl}/subscriptions/{subscriptionId}/payments"
        );

        AddAuthHeaders(request);

        var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<SubscriptionPaymentsListResponseDTO>(body, Opt);

        if (result == null)
            throw new Exception("Erro ao listar cobranças da assinatura.");

        return result;
    }

    #endregion

    #region Pagamentos

    public async Task<PaymentListResponseDTO> ListarCobrancasAsync(int offset = 0, int limit = 50)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"{_baseUrl}/payments?offset={offset}&limit={limit}"
        );

        AddAuthHeaders(request);

        var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<PaymentListResponseDTO>(body, Opt);

        if (result == null)
            throw new Exception("Erro ao desserializar resposta do Asaas (list payments).");

        return result;
    }

    public async Task<PaymentBillingInfoDTO> ObterBillingInfoPagamentoAsync(string paymentId)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"{_baseUrl}/payments/{paymentId}/billingInfo"
        );

        AddAuthHeaders(request);

        var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<PaymentBillingInfoDTO>(body, Opt);

        if (result == null)
            throw new Exception("Erro ao desserializar resposta do Asaas (billingInfo).");

        return result;
    }

    #endregion

}