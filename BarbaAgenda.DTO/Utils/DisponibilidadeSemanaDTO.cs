namespace BarbaAgenda.DTO.Utils;

public class FuncionarioDisponibilidadeSemanaDTO
{
    public int FuncionarioId { get; set; }

    public List<DisponibilidadeDiaDTO> Dias { get; set; } = new();
}
