namespace BarbaAgenda.DAO.Entities;

public partial class RegraFidelidade
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }
    public Empresa? Empresa { get; set; }

    public int ServicoId { get; set; }
    public Servico? Servico { get; set; }

    public int QuantidadeNecessaria { get; set; }

    public bool Ativa { get; set; }

    public DateTime DataCriacao { get; set; }
}
