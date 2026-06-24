using Microsoft.AspNetCore.Http;

namespace BarbaAgenda.DTO.Entities;

public class PerfilDTO
{
    public int Id { get; set; }
    public int EmpresaId { get; set; }

    public string? LogoUrl { get; set; }
    public string? CapaUrl { get; set; }

    public IFormFile? LogoFile { get; set; }
    public IFormFile? CapaFile { get; set; }

    public string? Descricao { get; set; }

    public string? Instagram { get; set; }
    public string? WhatsApp { get; set; }

    public string? CorPrimaria { get; set; }
}