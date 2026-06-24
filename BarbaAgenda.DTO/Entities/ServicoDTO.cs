namespace BarbaAgenda.DTO.Entities;

public class ServicoDTO
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }

    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int DuracaoMinutos { get; set; }

    public bool Ativo { get; set; }

    public DateTime DataCriacao { get; set; }

    public List<FuncionarioServicoDTO>? FuncionarioServicos { get; set; }
}
