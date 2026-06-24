namespace BarbaAgenda.DTO.Entities;

public class FidelidadeClienteDTO
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }

    public int ClienteId { get; set; }

    public int ServicoId { get; set; }

    public string? NomeServico { get; set; }

    public int QuantidadeAtual { get; set; }

    public bool PremioDisponivel { get; set; }

    public DateTime? DataUltimaAtualizacao { get; set; }
}
