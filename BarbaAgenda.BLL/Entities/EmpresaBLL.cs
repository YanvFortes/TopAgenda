using AutoMapper;
using AutoMapper.QueryableExtensions;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Utils;
using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Utils;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.BLL.Entities;

public class EmpresaBLL : IEmpresaBLL
{
    private readonly IEmpresaDAL _dal;
    private readonly IMapper _mapper;
    private readonly IUsuarioContexto _usuarioContexto;

    public EmpresaBLL(IEmpresaDAL dal, IMapper mapper, IUsuarioContexto usuarioContexto)
    {
        _dal = dal;
        _mapper = mapper;
        _usuarioContexto = usuarioContexto;
    }

    public async Task<PagedResultDTO<EmpresaDTO>> ObterPaginadoAsync(
        int page,
        int size,
        string? search)
    {
        if (page <= 0) page = 1;
        if (size <= 0) size = 10;

        var query = _dal.GetQuery(true);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var like = $"%{search.Trim()}%";
            query = query.Where(x => EF.Functions.ILike(x.Nome, like));
        }

        var total = await query.CountAsync();

        var itens = await query
            .OrderBy(x => x.Nome)
            .Skip((page - 1) * size)
            .Take(size)
            .ProjectTo<EmpresaDTO>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new(itens, total, search ?? "");
    }

    public async Task<EmpresaDTO?> ObterPorIdAsync(int id)
    {
        return await _dal.GetQuery(true)
            .Where(x => x.Id == id)
            .ProjectTo<EmpresaDTO>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<RetornoDTO<bool>> CriarAsync(EmpresaDTO dto)
    {
        dto.Slug = SlugHelper.GerarSlug(dto.Nome);
        await _dal.CreateAsync(dto);
        return new(true, "Empresa criada.");
    }

    public async Task<RetornoDTO<bool>> AtualizarAsync(EmpresaDTO dto)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();
        if (empresaId == null)
            return new(false, "Empresa inválida.");

        var empresa = await _dal.GetByIdAsync(empresaId.Value);
        if (empresa == null)
            return new(false, "Empresa não encontrada.");

        empresa.Nome = dto.Nome;
        empresa.Cnpj = dto.Cnpj;
        empresa.Telefone = dto.Telefone;
        empresa.Endereco = dto.Endereco;
        empresa.Cidade = dto.Cidade;
        empresa.Estado = dto.Estado;
        empresa.Cep = dto.Cep;

        await _dal.EditAsync(empresaId.Value, empresa);

        return new(true, "Empresa atualizada.");
    }


}
