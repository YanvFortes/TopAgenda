using AutoMapper;
using AutoMapper.QueryableExtensions;
using BarbaAgenda.DAL.Base;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DAO.Context;
using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Enums;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.DAL.Entities;

public class AssinaturaDAL
    : BaseDAL<Assinatura, AssinaturaDTO>, IAssinaturaDAL
{
    public AssinaturaDAL(AgendaDbContext context, IMapper mapper)
        : base(context, mapper)
    {
    }

    public async Task<AssinaturaDTO?> ObterPorEmpresaAsync(int empresaId)
    {
        var entity = await GetQuery(true, x => x.Plano)
            .FirstOrDefaultAsync(x => x.EmpresaId == empresaId);

        return entity == null
            ? null
            : Mapper.Map<AssinaturaDTO>(entity);
    }

    public async Task<AssinaturaDTO?> ObterPorSubscriptionIdAsync(string subscriptionId)
    {
        return await GetQuery()
            .Where(x => x.SubscriptionId == subscriptionId)
            .ProjectTo<AssinaturaDTO>(Mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> EmpresaPossuiAssinaturaAsync(int empresaId)
    {
        return await GetQuery()
            .AnyAsync(x => x.EmpresaId == empresaId);
    }

    public async Task<bool> AtualizarStatusAsync(int empresaId, StatusAssinatura status)
    {
        var entity = await GetQuery(false)
            .FirstOrDefaultAsync(x => x.EmpresaId == empresaId);

        if (entity == null)
            return false;

        entity.Status = status;

        await DataContext.SaveChangesAsync();

        return true;
    }

    public async Task<bool> AtualizarProximaCobrancaAsync(int empresaId, DateTime data)
    {
        var entity = await GetQuery(false)
            .FirstOrDefaultAsync(x => x.EmpresaId == empresaId);

        if (entity == null)
            return false;

        entity.ProximaCobranca = data;

        await DataContext.SaveChangesAsync();

        return true;
    }
}