namespace BarbaAgenda.DAO.Entities;

public partial class FuncionarioDisponibilidade
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }
    public Empresa? Empresa { get; set; }

    public int FuncionarioId { get; set; }
    public Funcionario? Funcionario { get; set; }

    public DayOfWeek DiaSemana { get; set; }

    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFim { get; set; }
}