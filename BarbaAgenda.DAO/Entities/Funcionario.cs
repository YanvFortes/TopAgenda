namespace BarbaAgenda.DAO.Entities;

public partial class Funcionario
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }
    public Empresa? Empresa { get; set; }

    public string Nome { get; set; } = string.Empty;
    public string Funcao { get; set; } = string.Empty;

    public bool Ativo { get; set; }

    public DateTime DataCriacao { get; set; }

    public ICollection<Agendamento>? Agendamentos { get; set; }
    public ICollection<FuncionarioServico>? FuncionarioServicos { get; set; }
    public ICollection<FuncionarioDisponibilidade>? Disponibilidades { get; set; }
    public ICollection<FuncionarioBloqueio>? Bloqueios { get; set; }
}