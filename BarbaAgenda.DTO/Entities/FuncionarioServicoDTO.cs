namespace BarbaAgenda.DTO.Entities;

public class FuncionarioServicoDTO
{
    public int FuncionarioId { get; set; }
    public int ServicoId { get; set; }
    public int EmpresaId { get; set; }
    public decimal PercentualComissao { get; set; }
    public decimal? ValorFixoComissao { get; set; }
    public decimal? PrecoPersonalizado { get; set; }
}
