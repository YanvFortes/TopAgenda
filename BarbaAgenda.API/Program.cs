using AutoMapper;
using BarbaAgenda.API.Config;
using BarbaAgenda.BLL.Entities;
using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Services;
using BarbaAgenda.BLL.Services.Interfaces;
using BarbaAgenda.BLL.Utils;
using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DAL.Entities;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DAO;
using BarbaAgenda.DAO.Context;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AgendaDbContext>(options =>
options.UseNpgsql(
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection"),
    o => o.EnableRetryOnFailure()
));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseNpgsql(
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection"),
    o => o.EnableRetryOnFailure()
));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.User.AllowedUserNameCharacters = null;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddHttpClient();
builder.Services.AddMemoryCache();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpContextAccessor();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins(
                "https://topagendabr.com",
                "https://www.topagendabr.com",
                "https://barba-agenda-portal.vercel.app"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});


//Services
builder.Services.AddScoped<IAsaasService, AsaasService>();
builder.Services.AddScoped<IRelatorioService, RelatorioService>();
builder.Services.AddHttpClient<ICepService, CepService>();
builder.Services.AddHttpClient<IWhatsappService, WhatsappService>();

//BLL
builder.Services.AddScoped<IAgendamentoBLL, AgendamentoBLL>();
builder.Services.AddScoped<IAssinaturaBLL, AssinaturaBLL>();
builder.Services.AddScoped<IAutenticacaoBLL, AutenticacaoBLL>();
builder.Services.AddScoped<IClienteBLL, ClienteBLL>();
builder.Services.AddScoped<IDashboardBLL, DashboardBLL>();
builder.Services.AddScoped<IEmpresaBLL, EmpresaBLL>();
builder.Services.AddScoped<IFuncionarioBLL, FuncionarioBLL>();
builder.Services.AddScoped<IFuncionarioServicoBLL, FuncionarioServicoBLL>();
builder.Services.AddScoped<IFuncionarioDisponibilidadeBLL, FuncionarioDisponibilidadeBLL>();
builder.Services.AddScoped<IFuncionarioBloqueioBLL, FuncionarioBloqueioBLL>();
builder.Services.AddScoped<IMovimentacaoEstoqueBLL, MovimentacaoEstoqueBLL>();
builder.Services.AddScoped<IPerfilBLL, PerfilBLL>();
builder.Services.AddScoped<IPlanoBLL, PlanoBLL>();
builder.Services.AddScoped<IProdutoBLL, ProdutoBLL>();
builder.Services.AddScoped<IPagamentoBLL, PagamentoBLL>();
builder.Services.AddScoped<IRegraFidelidadeBLL, RegraFidelidadeBLL>();
builder.Services.AddScoped<IRelatorioBLL, RelatorioBLL>();
builder.Services.AddScoped<IFidelidadeClienteBLL, FidelidadeClienteBLL>();
builder.Services.AddScoped<IRoleBLL, RoleBLL>();
builder.Services.AddScoped<IServicoBLL, ServicoBLL>();
builder.Services.AddScoped<IUsuarioBLL, UsuarioBLL>();
builder.Services.AddScoped<IWebhookBLL, WebhookBLL>();

//DAL
builder.Services.AddScoped<IAgendamentoDAL, AgendamentoDAL>();
builder.Services.AddScoped<IAssinaturaDAL, AssinaturaDAL>();
builder.Services.AddScoped<IClienteDAL, ClienteDAL>();
builder.Services.AddScoped<IEmpresaDAL, EmpresaDAL>();
builder.Services.AddScoped<IFuncionarioDAL, FuncionarioDAL>();
builder.Services.AddScoped<IFuncionarioDisponibilidadeDAL, FuncionarioDisponibilidadeDAL>();
builder.Services.AddScoped<IFuncionarioBloqueioDAL, FuncionarioBloqueioDAL>();
builder.Services.AddScoped<IMovimentacaoEstoqueDAL, MovimentacaoEstoqueDAL>();
builder.Services.AddScoped<IPagamentoDAL, PagamentoDAL>();
builder.Services.AddScoped<IPerfilDAL, PerfilDAL>();
builder.Services.AddScoped<IPlanoDAL, PlanoDAL>();
builder.Services.AddScoped<IProdutoDAL, ProdutoDAL>();
builder.Services.AddScoped<IRegraFidelidadeDAL, RegraFidelidadeDAL>();
builder.Services.AddScoped<IFidelidadeClienteDAL, FidelidadeClienteDAL>();
builder.Services.AddScoped<IRoleDAL, RoleDAL>();
builder.Services.AddScoped<IServicoDAL, ServicoDAL>();
builder.Services.AddScoped<IUsuarioDAL, UsuarioDAL>();
builder.Services.AddScoped<IWebhookDAL, WebhookDAL>();

//Utils
builder.Services.AddScoped<IEncriptador, Encriptador>();
builder.Services.AddScoped<IGeradorToken, GeradorToken>();
builder.Services.AddScoped<IUsuarioContexto, UsuarioContexto>();
builder.Services.AddScoped<IArquivoHelper, ArquivoHelper>();
builder.Services.AddScoped<IPlanoUtils, PlanoUtils>();
builder.Services.AddHttpClient<IEmailUtils, EmailUtils>();
builder.Services.AddScoped<RateLimiterUtils>();

//Mapper
builder.Services.AddSingleton(provider =>
{
    var loggerFactory = provider.GetRequiredService<ILoggerFactory>();

    var config = new MapperConfiguration(cfg =>
    {
        cfg.AddMaps(AppDomain.CurrentDomain.GetAssemblies());
    }, loggerFactory);

    return config.CreateMapper();
});

//Token
builder.Services.AddScoped<ITokenContexto, TokenContexto>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSignalR().AddJsonProtocol(opt => opt.PayloadSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase);
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["AuthToken:Issuer"],
        ValidAudience = builder.Configuration["AuthToken:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["AuthToken:ChaveSecreta"])),
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = ctx =>
        {
            var accessToken = ctx.Request.Query["access_token"];
            var path = ctx.HttpContext.Request.Path;
            ctx.Token = accessToken;

            return Task.CompletedTask;
        }
    };
    options.MapInboundClaims = false;
});
builder.Services.AddAuthorization();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "BarbaAgenda API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Cole **apenas** o token JWT. O prefixo 'Bearer' será adicionado automaticamente."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
{
    {
        new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference
            {
                Id = "Bearer",
                Type = ReferenceType.SecurityScheme
            }
        },
        Array.Empty<string>()
    }
});
});

var configuracoes = new Configuracao();
builder.Configuration.GetSection(nameof(Configuracao)).Bind(configuracoes);
BarbaAgenda.BLL.Config.Configuracao.CredencialAsaas = configuracoes.CredencialAsaas;
BarbaAgenda.BLL.Config.Configuracao.UrlAsaas = configuracoes.UrlAsaas;
BarbaAgenda.BLL.Config.Configuracao.WebhookAsaas = configuracoes.WebhookAsaas;
BarbaAgenda.BLL.Config.Configuracao.BrevoApiKey = configuracoes.BrevoApiKey;

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://*:{port}");

builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();


app.UseStaticFiles();

app.UseRouting();

app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapHealthChecks("/health");

app.Run();