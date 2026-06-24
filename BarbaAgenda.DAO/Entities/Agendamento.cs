using BarbaAgenda.DTO.Enums;

namespace BarbaAgenda.DAO.Entities;

public partial class Agendamento
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }
    public Empresa? Empresa { get; set; }

    public int FuncionarioId { get; set; }
    public Funcionario? Funcionario { get; set; }

    public int ServicoId { get; set; }
    public Servico? Servico { get; set; }

    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public DateTime Inicio { get; set; }
    public DateTime Fim { get; set; }

    public StatusAgendamento Status { get; set; }

    public decimal ValorServico { get; set; }
    public decimal ValorComissao { get; set; }

    public DateTime DataCriacao { get; set; }
}