namespace BarbaAgenda.BLL.Utils.Interfaces;

public interface IEmailUtils
{
    Task EnviarResetSenhaAsync(
        string email,
        string nome,
        string linkReset);

    Task EnviarConfirmacaoCadastroAsync(
        string email,
        string nome,
        string linkConfirmacao);

    Task EnviarAvisoAgendamentoDonoAsync(
    string email,
    string nomeEmpresa,
    string nomeCliente,
    string telefoneCliente,
    string nomeServico,
    string nomeFuncionario,
    DateTime inicio);

    Task EnviarConfirmacaoAgendamentoClienteAsync(
        string email,
        string nomeCliente,
        string nomeEmpresa,
        string nomeServico,
        string nomeFuncionario,
        decimal valorServico,
        DateTime inicio);
}