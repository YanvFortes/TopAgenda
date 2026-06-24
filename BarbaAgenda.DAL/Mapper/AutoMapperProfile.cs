using AutoMapper;
using BarbaAgenda.DAO.Entities;
using BarbaAgenda.DTO.Entities;
using Microsoft.AspNetCore.Identity;

namespace BarbaAgenda.DAL.Mapper;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<AgendamentoDTO, Agendamento>()
            .ForMember(x => x.Cliente, opt => opt.Ignore())
            .ForMember(x => x.Funcionario, opt => opt.Ignore())
            .ForMember(x => x.Servico, opt => opt.Ignore())
            .ForMember(x => x.Empresa, opt => opt.Ignore());
        CreateMap<Assinatura, AssinaturaDTO>().ReverseMap();
        CreateMap<Cliente, ClienteDTO>().ReverseMap();
        CreateMap<Empresa, EmpresaDTO>().ReverseMap();
        CreateMap<FidelidadeCliente, FidelidadeClienteDTO>().ReverseMap();
        CreateMap<Funcionario, FuncionarioDTO>().ReverseMap();
        CreateMap<FuncionarioDisponibilidade, FuncionarioDisponibilidadeDTO>().ReverseMap();
        CreateMap<FuncionarioServico, FuncionarioServicoDTO>().ReverseMap();
        CreateMap<FuncionarioBloqueio, FuncionarioBloqueioDTO>().ReverseMap();
        CreateMap<MovimentacaoEstoque, MovimentacaoEstoqueDTO>().ReverseMap();
        CreateMap<Pagamento, PagamentoDTO>().ReverseMap();
        CreateMap<Perfil, PerfilDTO>().ReverseMap();
        CreateMap<Plano, PlanoDTO>().ReverseMap();
        CreateMap<Produto, ProdutoDTO>().ReverseMap();
        CreateMap<RegraFidelidade, RegraFidelidadeDTO>().ReverseMap();
        CreateMap<Servico, ServicoDTO>().ReverseMap();
        CreateMap<TipoUsuario, TipoUsuarioDTO>().ReverseMap();
        CreateMap<Usuario, UsuarioDTO>().ReverseMap();

        CreateMap<Agendamento, AgendamentoDTO>()
            .ForMember(d => d.ClienteNome,
                opt => opt.MapFrom(x => x.Cliente.Nome))
            .ForMember(d => d.FuncionarioNome,
                opt => opt.MapFrom(x => x.Funcionario.Nome))
            .ForMember(d => d.ServicoNome,
                opt => opt.MapFrom(x => x.Servico.Nome));

        CreateMap<IdentityRole, RoleDTO>().ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name));
        CreateMap<RoleDTO, IdentityRole>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.NormalizedName,
                opt => opt.MapFrom(src => src.Name.ToUpper()));
    }
}
