using AutoMapper;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Services.Interfaces;
using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Enums;
using BarbaAgenda.DTO.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.BLL.Entities;

public class PagamentoBLL : IPagamentoBLL
{
    private readonly IUsuarioContexto _usuarioContexto;
    private readonly IPlanoDAL _planoDAL;
    private readonly IEmpresaDAL _empresaDAL;
    private readonly IUsuarioDAL _usuarioDAL;
    private readonly IPagamentoDAL _pagamentoDAL;
    private readonly IAsaasService _asaasService;
    private readonly IMapper _mapper;
    private readonly IHttpContextAccessor _httpContext;

    public PagamentoBLL(
        IPagamentoDAL pagamentoDAL,
        IPlanoDAL planoDAL,
        IEmpresaDAL empresaDAL,
        IUsuarioDAL usuarioDAL,
        IUsuarioContexto usuarioContexto,
        IAsaasService asaasService,
        IMapper mapper,
        IHttpContextAccessor httpContext)
    {
        _pagamentoDAL = pagamentoDAL;
        _empresaDAL = empresaDAL;
        _planoDAL = planoDAL;
        _usuarioDAL = usuarioDAL;
        _usuarioContexto = usuarioContexto;
        _asaasService = asaasService;
        _mapper = mapper;
        _httpContext = httpContext;
    }

    public async Task<RetornoDTO<bool>> CriarAssinaturaPlanoAsync(
        int planoId,
        CartaoDTO cartao)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        var usuarioId = await _usuarioContexto.ObterUsuarioIdAsync();

        if (empresaId == null)
            return new(false, "Empresa inválida");

        var plano = await _planoDAL.GetQuery(true)
            .FirstOrDefaultAsync(x => x.Id == planoId);

        if (plano == null)
            return new(false, "Plano inválido");

        var empresa = await _empresaDAL.GetByIdAsync(empresaId.Value);
        var usuario = await _usuarioDAL.GetByIdAsync(usuarioId.Value);

        if (empresa == null || usuario == null)
            return new(false, "Dados inválidos");

        string customerId = empresa.CustomerId;

        if (string.IsNullOrWhiteSpace(customerId))
        {
            var cliente = await _asaasService.CriarClienteAsync(new()
            {
                Name = $"{usuario.Nome} - {empresa.Nome}",
                CpfCnpj = string.IsNullOrWhiteSpace(empresa.Cnpj)
                    ? usuario.CPF
                    : empresa.Cnpj,
                Email = usuario.Email,
                Phone = empresa.Telefone ?? usuario.Telefone,
                MobilePhone = usuario.Telefone,
                Address = empresa.Endereco,
                AddressNumber = "S/N",
                Province = empresa.Cidade,
                PostalCode = empresa.Cep,
                ExternalReference = empresa.Id.ToString(),
                NotificationDisabled = false,
                Company = empresa.Nome,
                Observations = "Cliente criado automaticamente pelo BarbaAgenda"
            });

            empresa.CustomerId = cliente.Id;

            await _empresaDAL.EditAsync(
                empresa.Id,
                _mapper.Map<EmpresaDTO>(empresa));

            customerId = cliente.Id;
        }

        var assinatura = await _asaasService.CriarAssinaturaCartaoAsync(new()
        {
            Customer = customerId,
            BillingType = "CREDIT_CARD",
            Value = plano.PrecoMensal,
            Cycle = "MONTHLY",
            NextDueDate = DateTime.UtcNow.AddDays(1),

            Description = $"Plano {plano.Nome} - BarbaAgenda",
            ExternalReference = $"empresa_{empresa.Id}",

            CreditCard = new()
            {
                HolderName = cartao.NomeTitular,
                Number = cartao.Numero,
                ExpiryMonth = cartao.MesExpiracao,
                ExpiryYear = cartao.AnoExpiracao,
                Ccv = cartao.Cvv
            },

            CreditCardHolderInfo = new()
            {
                Name = usuario.Nome,
                Email = usuario.Email,
                CpfCnpj = string.IsNullOrWhiteSpace(usuario.CPF)
                    ? empresa.Cnpj
                    : usuario.CPF,
                PostalCode = empresa.Cep,
                AddressNumber = "S/N",
                Phone = usuario.Telefone ?? empresa.Telefone
            },
            RemoteIp = _httpContext.HttpContext?
                .Connection?
                .RemoteIpAddress?
                .ToString() ?? "127.0.0.1"
        });

        await _pagamentoDAL.CreateAsync(new PagamentoDTO
        {
            EmpresaId = empresaId.Value,
            PlanoId = planoId,
            Valor = plano.PrecoMensal,
            Metodo = MetodoPagamento.Cartao,
            Status = StatusPagamento.Pendente,
            SubscriptionId = assinatura.Id,
            DataCriacao = DateTime.UtcNow
        });

        return new(true, "Assinatura criada");
    }

    public async Task<RetornoDTO<bool>> AtualizarPlanoAsync(int planoId)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        if (empresaId == null)
            return new(false, "Empresa inválida");

        var empresa = await _empresaDAL.GetByIdAsync(empresaId.Value);

        if (empresa == null)
            return new(false, "Empresa inválida");

        var plano = await _planoDAL.GetQuery(true)
            .FirstOrDefaultAsync(x => x.Id == planoId);

        if (plano == null)
            return new(false, "Plano inválido");

        var pagamento = await _pagamentoDAL
            .GetQuery(true)
            .Where(x => x.EmpresaId == empresaId)
            .OrderByDescending(x => x.Id)
            .FirstOrDefaultAsync();

        if (pagamento == null)
            return new(false, "Assinatura não encontrada");

        await _asaasService.RemoverAssinaturaAsync(pagamento.SubscriptionId);

        var novaAssinatura = await _asaasService.CriarAssinaturaAsync(new()
        {
            Customer = empresa.CustomerId,
            BillingType = "CREDIT_CARD",
            Value = plano.PrecoMensal,
            Cycle = "MONTHLY",
            NextDueDate = DateTime.UtcNow.AddDays(1),
            Description = $"Plano {plano.Nome} - BarbaAgenda",
            ExternalReference = $"empresa_{empresa.Id}"
        });

        pagamento.SubscriptionId = novaAssinatura.Id;
        pagamento.PlanoId = planoId;

        await _pagamentoDAL.EditAsync(
            pagamento.Id,
            _mapper.Map<PagamentoDTO>(pagamento));

        return new(true, "Plano atualizado");
    }

    public async Task<RetornoDTO<bool>> AtualizarCartaoAsync(CartaoDTO cartao)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        var usuarioId = await _usuarioContexto.ObterUsuarioIdAsync();

        if (empresaId == null)
            return new(false, "Empresa inválida");

        var usuario = await _usuarioDAL.GetByIdAsync(usuarioId.Value);
        var empresa = await _empresaDAL.GetByIdAsync(empresaId.Value);

        var pagamento = await _pagamentoDAL
            .GetQuery(true)
            .Where(x => x.EmpresaId == empresaId)
            .OrderByDescending(x => x.Id)
            .FirstOrDefaultAsync();

        if (pagamento == null)
            return new(false, "Assinatura não encontrada");

        await _asaasService.AtualizarCartaoAssinaturaAsync(
            pagamento.SubscriptionId,
            new()
            {
                CreditCard = new()
                {
                    HolderName = cartao.NomeTitular,
                    Number = cartao.Numero,
                    ExpiryMonth = cartao.MesExpiracao,
                    ExpiryYear = cartao.AnoExpiracao,
                    Ccv = cartao.Cvv
                },

                CreditCardHolderInfo = new()
                {
                    Name = usuario.Nome,
                    Email = usuario.Email,
                    CpfCnpj = string.IsNullOrWhiteSpace(usuario.CPF)
                        ? empresa.Cnpj
                        : usuario.CPF,
                    PostalCode = empresa.Cep,
                    AddressNumber = "S/N",
                    Phone = usuario.Telefone ?? empresa.Telefone
                },

                RemoteIp = _httpContext.HttpContext?
                    .Connection?
                    .RemoteIpAddress?
                    .ToString() ?? "127.0.0.1"
            });

        return new(true, "Cartão atualizado");
    }
}