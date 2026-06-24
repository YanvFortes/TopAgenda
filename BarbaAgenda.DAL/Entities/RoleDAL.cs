using AutoMapper;
using BarbaAgenda.DAL.Base;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DAO.Context;
using BarbaAgenda.DTO.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.DAL.Entities;

public class RoleDAL : BaseDAL<IdentityRole, RoleDTO>, IRoleDAL
{
    private readonly RoleManager<IdentityRole> _roleManager;

    public RoleDAL(
        AgendaDbContext context,
        IMapper mapper,
        RoleManager<IdentityRole> roleManager)
        : base(context, mapper)
    {
        _roleManager = roleManager;
    }

    public override IQueryable<IdentityRole> GetQuery(
        bool asNoTracking = true,
        params System.Linq.Expressions.Expression<Func<IdentityRole, object>>[] includes)
    {
        return _roleManager.Roles.AsNoTracking();
    }

    public async Task CriarAsync(RoleDTO dto)
    {
        var role = new IdentityRole(dto.Name);

        var result = await _roleManager.CreateAsync(role);

        if (!result.Succeeded)
            throw new Exception(string.Join(" | ",
                result.Errors.Select(e => e.Description)));
    }

    public async Task AtualizarAsync(RoleDTO dto)
    {
        var role = await _roleManager.FindByIdAsync(dto.Id)
                   ?? throw new Exception("Role não encontrada.");

        role.Name = dto.Name;
        role.NormalizedName = dto.Name.ToUpperInvariant();

        var result = await _roleManager.UpdateAsync(role);

        if (!result.Succeeded)
            throw new Exception(string.Join(" | ",
                result.Errors.Select(e => e.Description)));
    }

    public async Task ExcluirAsync(string id)
    {
        var role = await _roleManager.FindByIdAsync(id)
                   ?? throw new Exception("Role não encontrada.");

        var result = await _roleManager.DeleteAsync(role);

        if (!result.Succeeded)
            throw new Exception(string.Join(" | ",
                result.Errors.Select(e => e.Description)));
    }
}
