using BarbaAgenda.BLL.Config;
using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.BLL.Utils.Templates;
using System.Text;
using System.Text.Json;

namespace BarbaAgenda.BLL.Utils;

public class EmailUtils : IEmailUtils
{
    private readonly HttpClient _http;

    public EmailUtils(HttpClient http)
    {
        _http = http;
    }

    private async Task EnviarAsync(string email, string nome, string assunto, string html)
    {
        var body = new
        {
            sender = new
            {
                email = "no-reply@topagendabr.com.br",
                name = "Top Agenda"
            },
            to = new[]
            {
                new { email, name = nome }
            },
            subject = assunto,
            htmlContent = html
        };

        var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://api.brevo.com/v3/smtp/email");

        request.Headers.Add("api-key", Configuracao.BrevoApiKey);

        var json = JsonSerializer.Serialize(body);

        request.Content = new StringContent(
            json,
            Encoding.UTF8,
            "application/json");

        var response = await _http.SendAsync(request);

        response.EnsureSuccessStatusCode();
    }

    public async Task EnviarResetSenhaAsync(
        string email,
        string nome,
        string linkReset)
    {
        var html = ResetSenhaTemplate.Gerar(nome, linkReset);

        await EnviarAsync(
            email,
            nome,
            "Redefinir senha - Top Agenda",
            html);
    }

    public async Task EnviarConfirmacaoCadastroAsync(
        string email,
        string nome,
        string linkConfirmacao)
    {
        var html = ConfirmacaoCadastroTemplate.Gerar(nome, linkConfirmacao);

        await EnviarAsync(
            email,
            nome,
            "Confirme seu cadastro",
            html);
    }

    public async Task EnviarAvisoAgendamentoDonoAsync(
    string email,
    string nomeEmpresa,
    string nomeCliente,
    string telefoneCliente,
    string nomeServico,
    string nomeFuncionario,
    DateTime inicio)
    {
        var html = AvisoAgendamentoTemplate.Gerar(
            nomeEmpresa, nomeCliente, telefoneCliente,
            nomeServico, nomeFuncionario, inicio);

        await EnviarAsync(email, nomeEmpresa,
            $"Novo agendamento - {nomeCliente}", html);
    }

    public async Task EnviarConfirmacaoAgendamentoClienteAsync(
        string email,
        string nomeCliente,
        string nomeEmpresa,
        string nomeServico,
        string nomeFuncionario,
        decimal valorServico,
        DateTime inicio)
    {
        var html = ConfirmacaoAgendamentoClienteTemplate.Gerar(
            nomeCliente, nomeEmpresa, nomeServico,
            nomeFuncionario, valorServico, inicio);

        await EnviarAsync(email, nomeCliente,
            $"Agendamento confirmado - {nomeEmpresa}", html);
    }
}
