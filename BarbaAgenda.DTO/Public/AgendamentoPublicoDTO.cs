namespace BarbaAgenda.DTO.Public;

public class AgendamentoPublicoDTO
{
    public string SlugEmpresa { get; set; } = string.Empty;

    public int FuncionarioId { get; set; }
    public int ServicoId { get; set; }

    public DateTime Inicio { get; set; }

    public string NomeCliente { get; set; } = string.Empty;
    public string TelefoneCliente { get; set; } = string.Empty;
    public string EmailCliente { get; set; } = string.Empty;
}
