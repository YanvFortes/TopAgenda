using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Utils;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DTO.Asaas.Webhook;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Enums;
using BarbaAgenda.DTO.Utils;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace BarbaAgenda.BLL.Entities;

public class WebhookBLL : IWebhookBLL
{
    private readonly IWebhookDAL _webhookDAL;
    private readonly IAssinaturaDAL _assinaturaDAL;
    private readonly IPagamentoDAL _pagamentoDAL;

    public WebhookBLL(
        IWebhookDAL webhookDAL,
        IAssinaturaDAL assinaturaDAL,
        IPagamentoDAL pagamentoDAL)
    {
        _webhookDAL = webhookDAL;
        _assinaturaDAL = assinaturaDAL;
        _pagamentoDAL = pagamentoDAL;
    }

    public async Task<RetornoDTO<bool>> ProcessarWebhookAsaasAsync(AsaasWebhookDTO request)
    {
        try
        {
            if (request.Payment == null)
                return new(false, "Webhook inválido.");

            var jaProcessado = await _webhookDAL
                .GetQuery(true)
                .AnyAsync(x => x.PaymentId == request.Payment.Id);

            if (jaProcessado)
                return new(true, "Webhook já processado.");

            var payload = JsonSerializer.Serialize(request);

            var webhook = new WebhookDTO
            {
                Evento = request.Event,
                PaymentId = request.Payment.Id,
                SubscriptionId = request.Payment.Subscription,
                Valor = request.Payment.Value,
                Payload = payload,
                DataCriacao = DateTimeHelper.ToUtc(DateTime.Now)
            };

            await _webhookDAL.CreateAsync(webhook);

            var pagamentoDAO = await _pagamentoDAL
                .GetQuery(false)
                .FirstOrDefaultAsync(x =>
                    x.SubscriptionId == request.Payment.Subscription);

            if (pagamentoDAO != null)
            {
                if (request.Event == "PAYMENT_RECEIVED" ||
                    request.Event == "PAYMENT_CONFIRMED")
                {
                    var agoraUtc = DateTimeHelper.ToUtc(DateTime.Now);

                    pagamentoDAO.Status = StatusPagamento.Concluido;
                    pagamentoDAO.PaymentId = request.Payment.Id;
                    pagamentoDAO.DataPagamento = agoraUtc;

                    await _pagamentoDAL.EditAsync(
                        pagamentoDAO.Id,
                        new PagamentoDTO
                        {
                            Id = pagamentoDAO.Id,
                            EmpresaId = pagamentoDAO.EmpresaId,
                            PlanoId = pagamentoDAO.PlanoId,
                            Valor = pagamentoDAO.Valor,
                            Metodo = pagamentoDAO.Metodo,
                            Status = StatusPagamento.Concluido,
                            PaymentId = request.Payment.Id,
                            SubscriptionId = pagamentoDAO.SubscriptionId,
                            DataCriacao = pagamentoDAO.DataCriacao,
                            DataPagamento = agoraUtc
                        }
                    );
                }
            }

            if (!string.IsNullOrEmpty(request.Payment.Subscription))
            {
                var assinatura = await _assinaturaDAL
                    .ObterPorSubscriptionIdAsync(request.Payment.Subscription);

                if (assinatura != null)
                {
                    if (request.Event == "PAYMENT_RECEIVED" ||
                        request.Event == "PAYMENT_CONFIRMED")
                    {
                        assinatura.Status = StatusAssinatura.Ativa;
                        assinatura.ProximaCobranca = DateTimeHelper
                            .ToUtc(DateTime.Now.AddMonths(1));
                    }

                    if (request.Event == "PAYMENT_OVERDUE")
                    {
                        assinatura.Status = StatusAssinatura.Atrasada;
                    }

                    await _assinaturaDAL.EditAsync(assinatura.Id, assinatura);
                }
            }

            return new(true, "Webhook processado.");
        }
        catch
        {
            return new(false, "Erro ao processar webhook.");
        }
    }
}