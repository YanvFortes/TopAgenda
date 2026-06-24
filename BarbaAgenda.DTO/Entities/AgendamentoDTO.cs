using BarbaAgenda.DTO.Enums;

namespace BarbaAgenda.DTO.Entities;

public class AgendamentoDTO
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }

    public int FuncionarioId { get; set; }
    public string FuncionarioNome { get; set; } = string.Empty;

    public int ClienteId { get; set; }
    public string ClienteNome { get; set; } = string.Empty;

    public int ServicoId { get; set; }
    public string ServicoNome { get; set; } = string.Empty;

    public DateTime Inicio { get; set; }
    public DateTime Fim { get; set; }

    public StatusAgendamento Status { get; set; }

    public decimal ValorServico { get; set; }
    public decimal ValorComissao { get; set; }

    public DateTime DataCriacao { get; set; }
}
