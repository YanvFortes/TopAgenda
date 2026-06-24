namespace BarbaAgenda.DTO.Entities;

public class FuncionarioDisponibilidadeDTO
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }
    public int FuncionarioId { get; set; }

    public DayOfWeek DiaSemana { get; set; }

    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFim { get; set; }
}
