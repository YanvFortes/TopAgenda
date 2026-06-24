namespace BarbaAgenda.DAO.Entities;

public partial class Cliente
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }

    public Empresa Empresa { get; set; } = null!;

    public string Nome { get; set; } = string.Empty;

    public string Telefone { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public DateTime DataCriacao { get; set; }

    public ICollection<Agendamento> Agendamentos { get; set; } = new List<Agendamento>();

    public ICollection<FidelidadeCliente> Fidelidades { get; set; } = new List<FidelidadeCliente>();
}