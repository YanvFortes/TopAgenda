namespace BarbaAgenda.DTO.Entities;

public class FuncionarioDTO
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }

    public string Nome { get; set; } = string.Empty;
    public string Funcao { get; set; } = string.Empty;

    public bool Ativo { get; set; }

    public DateTime DataCriacao { get; set; }
}
