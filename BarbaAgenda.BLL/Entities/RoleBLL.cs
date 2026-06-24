using AutoMapper;
using AutoMapper.QueryableExtensions;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.BLL.Entities;

public class RoleBLL : IRoleBLL
{
    private readonly IRoleDAL _roleDAL;
    private readonly IMapper _mapper;

    public RoleBLL(IRoleDAL roleDAL, IMapper mapper)
    {
        _roleDAL = roleDAL;
        _mapper = mapper;
    }

    public async Task<PagedResultDTO<RoleDTO>> ObterPaginadoAsync(
        int page,
        int size,
        string? search)
    {
        if (page <= 0) page = 1;
        if (size <= 0) size = 10;

        var query = _roleDAL.GetQuery(true);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var like = $"%{search.Trim()}%";
            query = query.Where(r =>
                EF.Functions.ILike(r.Name!, like)); 
        }

        var total = await query.CountAsync();

        var itens = await query
            .OrderBy(r => r.Name)
            .Skip((page - 1) * size)
            .Take(size)
            .ProjectTo<RoleDTO>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new PagedResultDTO<RoleDTO>(itens, total, search ?? "");
    }

    public async Task<RoleDTO?> ObterPorIdAsync(string id)
    {
        return await _roleDAL
            .GetQuery(true)
            .Where(r => r.Id == id)
            .ProjectTo<RoleDTO>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<RetornoDTO<bool>> CriarAsync(RoleDTO dto)
    {
        try
        {
            await _roleDAL.CriarAsync(dto);
            return new(true, "Criado.");
        }
        catch (Exception ex)
        {
            return new(false, ex.Message);
        }
    }

    public async Task<RetornoDTO<bool>> AtualizarAsync(RoleDTO dto)
    {
        try
        {
            await _roleDAL.AtualizarAsync(dto);
            return new(true, "Atualizado.");
        }
        catch (Exception ex)
        {
            return new(false, ex.Message);
        }
    }

    public async Task<RetornoDTO<bool>> ExcluirAsync(string id)
    {
        try
        {
            await _roleDAL.ExcluirAsync(id);
            return new(true, "Excluído.");
        }
        catch (Exception ex)
        {
            return new(false, ex.Message);
        }
    }
}