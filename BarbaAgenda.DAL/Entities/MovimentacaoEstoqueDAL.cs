using AutoMapper;
using BarbaAgenda.DAL.Base;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DAO.Context;
using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;

namespace BarbaAgenda.DAL.Entities;

public class MovimentacaoEstoqueDAL : BaseDAL<MovimentacaoEstoque, MovimentacaoEstoqueDTO>, IMovimentacaoEstoqueDAL
{
    public MovimentacaoEstoqueDAL(AgendaDbContext context, IMapper mapper)
        : base(context, mapper)
    {
    }
}