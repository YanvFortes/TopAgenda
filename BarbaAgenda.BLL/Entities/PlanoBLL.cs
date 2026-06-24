using AutoMapper;
using AutoMapper.QueryableExtensions;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.BLL.Entities;

public class PlanoBLL : IPlanoBLL
{
    private readonly IPlanoDAL _dal;
    private readonly IMapper _mapper;

    public PlanoBLL(
        IPlanoDAL dal,
        IMapper mapper)
    {
        _dal = dal;
        _mapper = mapper;
    }

    public async Task<List<PlanoDTO>> ListarAsync()
    {
        return await _dal
            .GetQuery(true)
            .ProjectTo<PlanoDTO>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<PlanoDTO?> ObterAsync(int id)
    {
        return await _dal
            .GetQuery(true)
            .Where(x => x.Id == id)
            .ProjectTo<PlanoDTO>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<RetornoDTO<bool>> SalvarAsync(PlanoDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome))
            return new(false, "Nome do plano é obrigatório.");

        if (dto.Id == 0)
        {
            await _dal.CreateAsync(dto);
            return new(true, "Plano criado.");
        }

        var plano = await _dal
            .GetQuery()
            .FirstOrDefaultAsync(x => x.Id == dto.Id);

        if (plano == null)
            return new(false, "Plano não encontrado.");

        await _dal.EditAsync(dto.Id, dto);

        return new(true, "Plano atualizado.");
    }

    public async Task<RetornoDTO<bool>> ExcluirAsync(int id)
    {
        var plano = await _dal
            .GetQuery()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (plano == null)
            return new(false, "Plano não encontrado.");

        await _dal.DeleteAsync(id);

        return new(true, "Plano removido.");
    }
}