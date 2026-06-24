namespace BarbaAgenda.DAO.Entities;

public partial class FuncionarioBloqueio
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }
    public Empresa? Empresa { get; set; }

    public int FuncionarioId { get; set; }
    public Funcionario? Funcionario { get; set; }

    public string Motivo { get; set; } = string.Empty;
    public bool Recorrente { get; set; }

    public DayOfWeek? DiaSemana { get; set; }

    public DateTime? DataInicio { get; set; }
    public DateTime? DataFim { get; set; }

    public TimeSpan? HoraInicio { get; set; }
    public TimeSpan? HoraFim { get; set; }

    public bool Ativo { get; set; }
}
