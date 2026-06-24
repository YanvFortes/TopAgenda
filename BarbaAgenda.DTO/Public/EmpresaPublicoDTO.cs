namespace BarbaAgenda.DTO.Public;

public class EmpresaPublicoDTO
{
    public string Nome { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;

    public PerfilPublicoDTO? Perfil { get; set; }

    public List<FuncionarioPublicoDTO> Funcionarios { get; set; } = new();
    public List<ServicoPublicoDTO> Servicos { get; set; } = new();
}
