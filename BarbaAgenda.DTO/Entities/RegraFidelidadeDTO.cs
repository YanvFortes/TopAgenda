namespace BarbaAgenda.DTO.Entities;

public class RegraFidelidadeDTO
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }

    public int ServicoId { get; set; }

    public int QuantidadeNecessaria { get; set; }

    public bool Ativa { get; set; }

    public DateTime DataCriacao { get; set; }
}
