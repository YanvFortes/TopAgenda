using AutoMapper;
using BarbaAgenda.DAL.Base;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DAO.Context;
using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.DAL.Entities;

public class PagamentoDAL
   : BaseDAL<Pagamento, PagamentoDTO>, IPagamentoDAL
{
    public PagamentoDAL(AgendaDbContext context, IMapper mapper)
        : base(context, mapper)
    {
    }

    public async Task<List<Pagamento>> ListarPorEmpresaAsync(int empresaId)
    {
        return await GetQuery()
            .Where(x => x.EmpresaId == empresaId)
            .OrderByDescending(x => x.DataPagamento)
            .ToListAsync();
    }
}
