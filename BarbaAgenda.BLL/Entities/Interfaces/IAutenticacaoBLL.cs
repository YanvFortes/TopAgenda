using BarbaAgenda.DTO.Requests;
using BarbaAgenda.DTO.Utils;

namespace BarbaAgenda.BLL.Entities.Interfaces;

public interface IAutenticacaoBLL
{
    Task<RetornoDTO<string>> Login(AutenticacaoDTO entrada);
    Task<RetornoDTO<string>> RegisterAsync(RegisterRequestDTO dto);
    Task<RetornoDTO<bool>> EsqueciSenhaAsync(string email);
    Task<RetornoDTO<bool>> ResetarSenhaAsync(string email, string token, string novaSenha);
    Task<RetornoDTO<bool>> TrocarSenhaAsync(string userId, TrocarSenhaRequestDTO dto);
}
