namespace BarbaAgenda.DAO.Entities;

public partial class Perfil
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }
    public Empresa? Empresa { get; set; }

    public string? LogoUrl { get; set; }
    public string? CapaUrl { get; set; }

    public string? Descricao { get; set; }

    public string? Instagram { get; set; }
    public string? WhatsApp { get; set; }

    public string? CorPrimaria { get; set; }
}
