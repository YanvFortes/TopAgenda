namespace BarbaAgenda.DTO.Utils;

public class FuncionarioServicoConfigDTO
{
    public int ServicoId { get; set; }

    public string ServicoNome { get; set; } = string.Empty;

    public bool Vinculado { get; set; }

    public decimal PercentualComissao { get; set; }

    public decimal? ValorFixoComissao { get; set; }

    public decimal? PrecoPersonalizado { get; set; }
}
