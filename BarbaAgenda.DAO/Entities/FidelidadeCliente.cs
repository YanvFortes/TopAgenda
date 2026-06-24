namespace BarbaAgenda.DAO.Entities;

public partial class FidelidadeCliente
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }
    public Empresa? Empresa { get; set; }

    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public int ServicoId { get; set; }
    public Servico? Servico { get; set; }

    public int QuantidadeAtual { get; set; }

    public bool PremioDisponivel { get; set; }

    public DateTime? DataUltimaAtualizacao { get; set; }
}
