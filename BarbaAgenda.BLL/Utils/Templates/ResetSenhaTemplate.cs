namespace BarbaAgenda.BLL.Utils.Templates;

public static class ResetSenhaTemplate
{
    public static string Gerar(string nome, string link)
    {
        return $@"
            <html>
            <body style='font-family:Arial;background:#f4f4f4;padding:40px'>
            <div style='max-width:600px;margin:auto;background:white;border-radius:8px;overflow:hidden'>

            <div style='background:#c89b3c;padding:20px;text-align:center;color:white;font-size:22px;font-weight:bold'>
            BarbaAgenda
            </div>

            <div style='padding:30px'>

            <h2>Redefinir senha</h2>

            <p>Olá <b>{nome}</b>,</p>

            <p>Recebemos uma solicitação para redefinir sua senha.</p>

            <p>Clique no botão abaixo:</p>

            <div style='text-align:center;margin:30px 0'>
            <a href='{link}'
            style='background:#c89b3c;color:white;padding:14px 24px;text-decoration:none;border-radius:6px;font-weight:bold'>
            Redefinir senha
            </a>
            </div>

            <p>Se você não solicitou essa alteração, ignore este email.</p>

            </div>

            <div style='background:#fafafa;padding:15px;text-align:center;font-size:12px;color:#999'>
            © BarbaAgenda
            </div>

            </div>
            </body>
            </html>";
    }
}
