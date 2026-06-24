using AutoMapper;
using AutoMapper.QueryableExtensions;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.BLL.Entities;

public class PerfilBLL : IPerfilBLL
{
    private readonly IPerfilDAL _dal;
    private readonly IUsuarioContexto _usuarioContexto;
    private readonly IMapper _mapper;
    private readonly IArquivoHelper _arquivoHelper;

    public PerfilBLL(
        IPerfilDAL dal,
        IUsuarioContexto usuarioContexto,
        IMapper mapper,
        IArquivoHelper arquivoHelper)
    {
        _dal = dal;
        _usuarioContexto = usuarioContexto;
        _mapper = mapper;
        _arquivoHelper = arquivoHelper;
    }

    public async Task<PerfilDTO?> ObterAsync(int empresaId)
    {
        return await _dal
            .GetQuery(true)
            .Where(x => x.EmpresaId == empresaId)
            .ProjectTo<PerfilDTO>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<RetornoDTO<bool>> SalvarAsync(PerfilDTO dto)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        if (empresaId == null)
            return new(false, "Empresa inválida.");

        var perfil = await _dal
            .GetQuery()
            .FirstOrDefaultAsync(x => x.EmpresaId == empresaId);

        if (dto.LogoFile != null)
        {
            dto.LogoUrl = await _arquivoHelper.SalvarAsync(
                dto.LogoFile,
                "logos",
                empresaId.Value,
                perfil?.LogoUrl
            );
        }

        if (dto.CapaFile != null)
        {
            dto.CapaUrl = await _arquivoHelper.SalvarAsync(
                dto.CapaFile,
                "capas",
                empresaId.Value,
                perfil?.CapaUrl
            );
        }

        if (perfil == null)
        {
            dto.EmpresaId = empresaId.Value;

            await _dal.CreateAsync(dto);

            return new(true, "Perfil criado.");
        }

        dto.Id = perfil.Id;
        dto.EmpresaId = empresaId.Value;

        if (dto.LogoUrl == null)
            dto.LogoUrl = perfil.LogoUrl;

        if (dto.CapaUrl == null)
            dto.CapaUrl = perfil.CapaUrl;

        await _dal.EditAsync(perfil.Id, dto);

        return new(true, "Perfil atualizado.");
    }
}