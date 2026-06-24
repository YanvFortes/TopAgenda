namespace BarbaAgenda.DTO.Utils;

public class DisponibilidadeDiaDTO
{
    public DayOfWeek DiaSemana { get; set; }

    public TimeSpan? HoraInicio { get; set; }
    public TimeSpan? HoraFim { get; set; }
}
