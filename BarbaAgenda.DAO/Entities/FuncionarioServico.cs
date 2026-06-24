using BarbaAgenda.DAO.Entities;

public partial class FuncionarioServico
{
    public int FuncionarioId { get; set; }
    public Funcionario? Funcionario { get; set; }

    public int ServicoId { get; set; }
    public Servico? Servico { get; set; }

    public int EmpresaId { get; set; }
    public Empresa? Empresa { get; set; }

    public decimal PercentualComissao { get; set; }
    public decimal? ValorFixoComissao { get; set; }
    public decimal? PrecoPersonalizado { get; set; }
}