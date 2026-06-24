using AutoMapper;
using BarbaAgenda.DAL.Base;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DAO.Context;
using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.DAL.Entities;

public class FidelidadeClienteDAL
    : BaseDAL<FidelidadeCliente, FidelidadeClienteDTO>,
      IFidelidadeClienteDAL
{
    public FidelidadeClienteDAL(
        AgendaDbContext context,
        IMapper mapper)
        : base(context, mapper)
    {
    }
}