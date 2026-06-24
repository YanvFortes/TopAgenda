using AutoMapper;
using BarbaAgenda.DAL.Base;
using BarbaAgenda.DAO.Context;
using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using System.Linq.Expressions;

namespace BarbaAgenda.DAL.Entities.Interfaces;

public interface IUsuarioDAL
{
    IQueryable<Usuario> GetQuery(bool asNoTracking = true, params Expression<Func<Usuario, object>>[] includes);
    Task<UsuarioDTO?> GetByIdAsync(int id);
    Task<UsuarioDTO> CreateAsync(UsuarioDTO dto);
    Task<UsuarioDTO?> EditAsync(int id, UsuarioDTO dto);
    Task<bool> DeleteAsync(int id);
}
