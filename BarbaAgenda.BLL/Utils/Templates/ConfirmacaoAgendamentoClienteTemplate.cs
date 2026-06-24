namespace BarbaAgenda.BLL.Utils.Templates;

public static class ConfirmacaoAgendamentoClienteTemplate
{
    public static string Gerar(
        string nomeCliente,
        string nomeEmpresa,
        string nomeServico,
        string nomeFuncionario,
        decimal valorServico,
        DateTime inicio)
    {
        var dataFormatada = inicio.ToString("dd/MM/yyyy");
        var horaFormatada = inicio.ToString("HH:mm");
        var valorFormatado = valorServico.ToString("C", new System.Globalization.CultureInfo("pt-BR"));

        return $@"
<html>
<body style='margin:0;padding:0;background:#f4f4f4;font-family:Arial,sans-serif'>
<table width='100%' cellpadding='0' cellspacing='0'>
  <tr>
    <td align='center' style='padding:40px 16px'>
      <table width='600' cellpadding='0' cellspacing='0'
             style='background:#ffffff;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,0.08)'>

        <!-- Header -->
        <tr>
          <td style='background:#111827;padding:28px;text-align:center'>
            <img src='https://topagendabr.com.br/assets/imgs/logo.pn'
                 alt='Top Agenda' height='48'
                 style='display:block;margin:auto' />
          </td>
        </tr>

        <!-- Body -->
        <tr>
          <td style='padding:40px 36px'>
            <h2 style='margin:0 0 8px;color:#111827;font-size:22px'>
              Seu agendamento está confirmado! ✅
            </h2>
            <p style='margin:0 0 28px;color:#6b7280;font-size:14px'>
              {nomeEmpresa} · via Top Agenda
            </p>

            <!-- Card de detalhes -->
            <table width='100%' cellpadding='0' cellspacing='0'
                   style='background:#f9fafb;border-radius:8px;border:1px solid #e5e7eb'>
              <tr>
                <td style='padding:24px 28px'>
                  <table width='100%' cellpadding='0' cellspacing='0'>
                    {Linha("✂️ Serviço", nomeServico)}
                    {Linha("💼 Profissional", nomeFuncionario)}
                    {Linha("📆 Data", dataFormatada)}
                    {Linha("🕐 Horário", horaFormatada)}
                    {Linha("💰 Valor", valorFormatado)}
                  </table>
                </td>
              </tr>
            </table>

            <p style='margin:28px 0 0;color:#374151;font-size:14px;line-height:1.6'>
              Olá, <strong>{nomeCliente}</strong>! Seu agendamento foi confirmado pelo estabelecimento.
              Aguardamos você na data marcada. 😊
            </p>
          </td>
        </tr>

        <!-- Footer -->
        <tr>
          <td style='background:#f9fafb;padding:20px;text-align:center;
                     font-size:12px;color:#9ca3af;border-top:1px solid #f3f4f6'>
            © {DateTime.UtcNow.Year} Top Agenda · Todos os direitos reservados
          </td>
        </tr>

      </table>
    </td>
  </tr>
</table>
</body>
</html>";
    }

    private static string Linha(string label, string valor) => $@"
    <tr>
      <td style='padding:8px 0;color:#6b7280;font-size:14px;width:140px;
                 vertical-align:top'>{label}</td>
      <td style='padding:8px 0;color:#111827;font-size:14px;font-weight:bold;
                 vertical-align:top'>{valor}</td>
    </tr>";
}