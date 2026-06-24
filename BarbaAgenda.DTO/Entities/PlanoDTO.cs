namespace BarbaAgenda.DTO.Entities;

public class PlanoDTO
{
    public int Id { get; set; }

    public string Nome { get; set; } = null!;

    public decimal PrecoMensal { get; set; }

    public int LimiteFuncionarios { get; set; }

    public int LimiteServicos { get; set; }

    public int LimiteAgendamentosMes { get; set; }

    public bool PermiteRelatorios { get; set; }

    public bool PermiteWhatsapp { get; set; }

    public bool Ativo { get; set; }
}
