using BarbaAgenda.DTO.Utils;

namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IPagamentoBLL
{
    Task<RetornoDTO<bool>> CriarAssinaturaPlanoAsync(int planoId, CartaoDTO cartao);
    Task<RetornoDTO<bool>> AtualizarPlanoAsync(int planoId);
    Task<RetornoDTO<bool>> AtualizarCartaoAsync(CartaoDTO cartao);
}
