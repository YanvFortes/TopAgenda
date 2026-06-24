using AutoMapper;
using BarbaAgenda.DAL.Base;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DAO.Context;
using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.DAL.Entities;

public class PlanoDAL
   : BaseDAL<Plano, PlanoDTO>, IPlanoDAL
{
    public PlanoDAL(AgendaDbContext context, IMapper mapper)
        : base(context, mapper)
    {
    }

    public async Task<List<Plano>> ListarAtivosAsync()
    {
        return await GetQuery()
            .Where(x => x.Ativo)
            .OrderBy(x => x.PrecoMensal)
            .ToListAsync();
    }

    public async Task<Plano?> ObterPlanoPadraoAsync()
    {
        return await GetQuery()
            .Where(x => x.Ativo)
            .OrderBy(x => x.PrecoMensal)
            .FirstOrDefaultAsync();
    }
}
