using BarbaAgenda.DTO.Utils;

namespace BarbaAgenda.DTO.Requests;

public class CriarAssinaturaRequestDTO
{
    public int PlanoId { get; set; }

    public CartaoDTO Cartao { get; set; } = null!;
}
