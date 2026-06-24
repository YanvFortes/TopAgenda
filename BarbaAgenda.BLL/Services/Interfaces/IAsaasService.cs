using BarbaAgenda.DTO.Asaas.Customer;
using BarbaAgenda.DTO.Asaas.Payment;
using BarbaAgenda.DTO.Asaas.Subscription;

namespace BarbaAgenda.BLL.Services.Interfaces;

public interface IAsaasService
{
    #region Auth

    Task<bool> TestarAutenticacaoAsync();

    #endregion

    #region Clientes

    Task<CustomerResponseDTO> CriarClienteAsync(CustomerCreateRequestDTO entrada);
    Task<CustomerListResponseDTO> ListarClientesAsync(int offset = 0, int limit = 50);
    Task<CustomerResponseDTO> ObterClienteAsync(string id);
    Task<CustomerResponseDTO> AtualizarClienteAsync(string id, CustomerCreateRequestDTO entrada);
    Task<DeleteResponseDTO> RemoverClienteAsync(string id);

    #endregion

    #region Assinaturas

    Task<SubscriptionResponseDTO> CriarAssinaturaAsync(SubscriptionCreateRequestDTO entrada);
    Task<SubscriptionListResponseDTO> ListarAssinaturasAsync(int offset = 0, int limit = 50);
    Task<SubscriptionResponseDTO> CriarAssinaturaCartaoAsync(SubscriptionCreditCardCreateRequestDTO entrada);
    Task<SubscriptionResponseDTO> ObterAssinaturaAsync(string id);
    Task<SubscriptionResponseDTO> AtualizarAssinaturaAsync(string id, SubscriptionUpdateRequestDTO entrada);
    Task<SubscriptionDeleteResponseDTO> RemoverAssinaturaAsync(string id);
    Task AtualizarCartaoAssinaturaAsync(string subscriptionId, SubscriptionUpdateCreditCardRequestDTO entrada);
    Task<SubscriptionPaymentsListResponseDTO> ListarCobrancasAssinaturaAsync(string subscriptionId);

    #endregion

    #region Pagamentos

    Task<PaymentListResponseDTO> ListarCobrancasAsync(int offset = 0, int limit = 50);
    Task<PaymentBillingInfoDTO> ObterBillingInfoPagamentoAsync(string paymentId);

    #endregion
}
