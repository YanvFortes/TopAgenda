namespace BarbaAgenda.BLL.Utils.Templates;

public static class ConfirmacaoCadastroTemplate
{
    public static string Gerar(string nome, string link)
    {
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
            <img src='https://topagendabr.com.br/assets/imgs/logo.png'
                 alt='Top Agenda' height='48'
                 style='display:block;margin:auto' />
          </td>
        </tr>

        <!-- Body -->
        <tr>
          <td style='padding:40px 36px'>
            <h2 style='margin:0 0 16px;color:#111827;font-size:22px'>
              Conta criada com sucesso! 🎉
            </h2>
            <p style='margin:0 0 12px;color:#374151;font-size:15px;line-height:1.6'>
              Olá, <strong>{nome}</strong>!
            </p>
            <p style='margin:0 0 24px;color:#374151;font-size:15px;line-height:1.6'>
              Sua conta no <strong>Top Agenda</strong> foi criada com sucesso.
              Confirme seu e-mail clicando no botão abaixo para liberar o acesso completo.
            </p>
            <div style='text-align:center;margin:32px 0'>
              <a href='{link}'
                 style='background:#c89b3c;color:#ffffff;padding:14px 32px;
                        text-decoration:none;border-radius:6px;font-weight:bold;
                        font-size:15px;display:inline-block'>
                Confirmar meu e-mail
              </a>
            </div>
            <p style='margin:0;color:#6b7280;font-size:13px;line-height:1.6'>
              Se você não criou essa conta, ignore este e-mail.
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
}