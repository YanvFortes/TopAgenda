namespace BarbaAgenda.DAO.Entities;

public partial class Servico
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }
    public Empresa? Empresa { get; set; }

    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int DuracaoMinutos { get; set; }

    public bool Ativo { get; set; }

    public DateTime DataCriacao { get; set; }

    public ICollection<FuncionarioServico>? FuncionarioServicos { get; set; }
    public ICollection<Agendamento>? Agendamentos { get; set; }
}