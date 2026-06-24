using BarbaAgenda.DAO.Entities;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.DAO.Context;

public partial class AgendaDbContext : DbContext
{
    public AgendaDbContext()
    {
    }

    public AgendaDbContext(DbContextOptions<AgendaDbContext> options)
        : base(options)
    {
    }

    #region Identity

    public virtual DbSet<AspNetRole> AspNetRoles { get; set; }
    public virtual DbSet<AspNetRoleClaim> AspNetRoleClaims { get; set; }
    public virtual DbSet<AspNetUser> AspNetUsers { get; set; }
    public virtual DbSet<AspNetUserClaim> AspNetUserClaims { get; set; }
    public virtual DbSet<AspNetUserLogin> AspNetUserLogins { get; set; }
    public virtual DbSet<AspNetUserToken> AspNetUserTokens { get; set; }

    #endregion

    #region DbSets

    public virtual DbSet<Empresa> Empresas { get; set; }
    public virtual DbSet<Usuario> Usuarios { get; set; }
    public virtual DbSet<TipoUsuario> TiposUsuario { get; set; }
    public virtual DbSet<Funcionario> Funcionarios { get; set; }
    public virtual DbSet<FuncionarioServico> FuncionarioServicos { get; set; }
    public virtual DbSet<FuncionarioDisponibilidade> FuncionarioDisponibilidades { get; set; }
    public virtual DbSet<FuncionarioBloqueio> FuncionarioBloqueios { get; set; }
    public virtual DbSet<Cliente> Clientes { get; set; }
    public virtual DbSet<Servico> Servicos { get; set; }
    public virtual DbSet<Agendamento> Agendamentos { get; set; }
    public virtual DbSet<Perfil> Perfis { get; set; }
    public virtual DbSet<Produto> Produtos { get; set; }
    public virtual DbSet<MovimentacaoEstoque> MovimentacoesEstoque { get; set; }
    public virtual DbSet<Plano> Planos { get; set; }
    public virtual DbSet<Assinatura> Assinaturas { get; set; }
    public virtual DbSet<Pagamento> Pagamentos { get; set; }
    public virtual DbSet<FidelidadeCliente> FidelidadeClientes { get; set; }
    public virtual DbSet<RegraFidelidade> RegrasFidelidade { get; set; }
    public virtual DbSet<Webhook> Webhooks { get; set; }

    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        #region Identity

        modelBuilder.Entity<AspNetRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("AspNetRoles_pkey");

            entity.HasIndex(e => e.NormalizedName, "RoleNameIndex").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.NormalizedName).HasMaxLength(256);
        });

        modelBuilder.Entity<AspNetRoleClaim>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("AspNetRoleClaims_pkey");

            entity.HasOne(d => d.Role).WithMany(p => p.AspNetRoleClaims)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("AspNetRoleClaims_RoleId_fkey");
        });

        modelBuilder.Entity<AspNetUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("AspNetUsers_pkey");

            entity.HasIndex(e => e.NormalizedEmail, "EmailIndex");

            entity.HasIndex(e => e.NormalizedUserName, "UserNameIndex").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
            entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
            entity.Property(e => e.UserName).HasMaxLength(256);

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "AspNetUserRole",
                    r => r.HasOne<AspNetRole>().WithMany()
                        .HasForeignKey("RoleId")
                        .HasConstraintName("AspNetUserRoles_RoleId_fkey"),
                    l => l.HasOne<AspNetUser>().WithMany()
                        .HasForeignKey("UserId")
                        .HasConstraintName("AspNetUserRoles_UserId_fkey"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId").HasName("AspNetUserRoles_pkey");
                        j.ToTable("AspNetUserRoles");
                    });
        });

        modelBuilder.Entity<AspNetUserClaim>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("AspNetUserClaims_pkey");

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserClaims)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("AspNetUserClaims_UserId_fkey");
        });

        modelBuilder.Entity<AspNetUserLogin>(entity =>
        {
            entity.HasKey(e => new { e.LoginProvider, e.ProviderKey }).HasName("AspNetUserLogins_pkey");

            entity.Property(e => e.LoginProvider).HasMaxLength(128);
            entity.Property(e => e.ProviderKey).HasMaxLength(128);

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserLogins)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("AspNetUserLogins_UserId_fkey");
        });

        modelBuilder.Entity<AspNetUserToken>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name }).HasName("AspNetUserTokens_pkey");

            entity.Property(e => e.LoginProvider).HasMaxLength(128);
            entity.Property(e => e.Name).HasMaxLength(128);

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserTokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("AspNetUserTokens_UserId_fkey");
        });

        #endregion

        #region Empresa

        modelBuilder.Entity<Empresa>(entity =>
        {
            entity.ToTable("Empresas");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nome)
                .HasMaxLength(200)
                .IsRequired();

            entity.HasIndex(e => e.Slug)
                .IsUnique();

            entity.Property(e => e.Cnpj)
                .HasMaxLength(20)
                .IsRequired(false);

            entity.Property(e => e.Endereco)
                .HasMaxLength(250)
                .IsRequired();

            entity.Property(e => e.Cidade)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(e => e.Estado)
                .HasMaxLength(2)
                .IsRequired();

            entity.Property(e => e.Cep)
                .HasMaxLength(10)
                .IsRequired();

            entity.Property(e => e.Telefone)
                .HasMaxLength(20)
                .IsRequired(false);

            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            entity.Property(x => x.CustomerId)
                .HasMaxLength(120);

            entity.HasMany(e => e.Usuarios)
                .WithOne(u => u.Empresa)
                .HasForeignKey(u => u.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.Funcionarios)
                .WithOne(f => f.Empresa)
                .HasForeignKey(f => f.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.Servicos)
                .WithOne(s => s.Empresa)
                .HasForeignKey(s => s.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.Clientes)
                .WithOne(c => c.Empresa)
                .HasForeignKey(c => c.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.Agendamentos)
                .WithOne(a => a.Empresa)
                .HasForeignKey(a => a.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.Produtos)
                .WithOne(p => p.Empresa)
                .HasForeignKey(p => p.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        #endregion

        #region TipoUsuario

        modelBuilder.Entity<TipoUsuario>(entity =>
        {
            entity.ToTable("TiposUsuario");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Descricao)
                .HasMaxLength(100)
                .IsRequired();
        });

        #endregion

        #region Usuario

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nome)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(e => e.Email)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(e => e.CPF)
                .HasMaxLength(20);

            entity.Property(e => e.Telefone)
                .HasMaxLength(20);

            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("NOW()");

            entity.Property(e => e.DataEdicao);

            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.EmpresaId);

            entity.HasOne(e => e.Empresa)
                .WithMany(e => e.Usuarios)
                .HasForeignKey(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.AspNetUser)
                .WithOne()
                .HasForeignKey<Usuario>(e => e.AspNetUserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.TipoUsuario)
                .WithMany(t => t.Usuarios)
                .HasForeignKey(e => e.TipoUsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        #endregion

        #region Cliente

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("Clientes");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.EmpresaId)
                .IsRequired();

            entity.Property(e => e.Nome)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(e => e.Telefone)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(e => e.Email)
               .HasMaxLength(200)
               .IsRequired();

            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("NOW()");

            entity.HasIndex(e => new { e.EmpresaId, e.Telefone });

            entity.HasOne(e => e.Empresa)
                .WithMany(e => e.Clientes)
                .HasForeignKey(e => e.EmpresaId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        #endregion

        #region Funcionario

        modelBuilder.Entity<Funcionario>(entity =>
        {
            entity.ToTable("Funcionarios");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nome)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(e => e.Funcao)
                .HasMaxLength(150);

            entity.Property(e => e.Ativo)
               .HasColumnType("boolean")
               .HasDefaultValue(true)
               .IsRequired();

            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("NOW()");

            entity.HasIndex(e => e.EmpresaId);

            entity.HasOne(e => e.Empresa)
                .WithMany(e => e.Funcionarios)
                .HasForeignKey(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        #endregion

        #region Servico

        modelBuilder.Entity<Servico>(entity =>
        {
            entity.ToTable("Servicos");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nome)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(e => e.Preco)
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(e => e.DuracaoMinutos)
                .HasColumnType("integer")
                .IsRequired();

            entity.Property(e => e.Ativo)
               .HasColumnType("boolean")
               .HasDefaultValue(true)
               .IsRequired();

            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("NOW()");

            entity.HasIndex(e => e.EmpresaId);

            entity.HasOne(e => e.Empresa)
                .WithMany(e => e.Servicos)
                .HasForeignKey(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        #endregion

        #region FuncionarioServico

        modelBuilder.Entity<FuncionarioServico>(entity =>
        {
            entity.ToTable("FuncionarioServicos");

            entity.HasKey(e => new { e.FuncionarioId, e.ServicoId });

            entity.Property(e => e.PercentualComissao)
                .HasPrecision(5, 2);

            entity.Property(e => e.ValorFixoComissao)
                .HasPrecision(18, 2);

            entity.Property(e => e.PrecoPersonalizado)
                .HasPrecision(18, 2);

            entity.HasIndex(e => e.EmpresaId);

            entity.HasOne(e => e.Funcionario)
                .WithMany(f => f.FuncionarioServicos)
                .HasForeignKey(e => e.FuncionarioId);

            entity.HasOne(e => e.Servico)
                .WithMany(s => s.FuncionarioServicos)
                .HasForeignKey(e => e.ServicoId);

            entity.HasOne(e => e.Empresa)
                .WithMany()
                .HasForeignKey(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        #endregion

        #region FuncionarioBloqueio

        modelBuilder.Entity<FuncionarioBloqueio>(entity =>
        {
            entity.ToTable("FuncionarioBloqueios");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Motivo)
                .HasMaxLength(250)
                .IsRequired();

            entity.Property(e => e.Recorrente)
                .HasColumnType("boolean")
                .HasDefaultValue(false)
                .IsRequired();

            entity.Property(e => e.DiaSemana)
                .HasColumnType("integer");

            entity.Property(e => e.HoraInicio)
                .HasColumnType("time")
                .IsRequired();

            entity.Property(e => e.HoraFim)
                .HasColumnType("time")
                .IsRequired();

            entity.Property(e => e.Ativo)
                .HasColumnType("boolean")
                .HasDefaultValue(true)
                .IsRequired();

            entity.HasIndex(e => new { e.EmpresaId, e.FuncionarioId });

            entity.HasOne(e => e.Funcionario)
                .WithMany(f => f.Bloqueios)
                .HasForeignKey(e => e.FuncionarioId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Empresa)
                .WithMany()
                .HasForeignKey(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        #endregion

        #region Agendamento

        modelBuilder.Entity<Agendamento>(entity =>
        {
            entity.ToTable("Agendamentos");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.ValorServico)
                .HasPrecision(18, 2);

            entity.Property(e => e.ValorComissao)
                .HasPrecision(18, 2);

            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("NOW()");

            entity.HasIndex(e => new { e.EmpresaId, e.FuncionarioId, e.Inicio });

            entity.Property(e => e.Status)
                  .HasConversion<int>()
                  .IsRequired();

            entity.HasOne(e => e.Empresa)
                .WithMany(e => e.Agendamentos)
                .HasForeignKey(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Funcionario)
                .WithMany(f => f.Agendamentos)
                .HasForeignKey(e => e.FuncionarioId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Servico)
                .WithMany(s => s.Agendamentos)
                .HasForeignKey(e => e.ServicoId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Cliente)
                .WithMany(c => c.Agendamentos)
                .HasForeignKey(e => e.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        #endregion

        #region Perfil

        modelBuilder.Entity<Perfil>(entity =>
        {
            entity.ToTable("Perfis");

            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.EmpresaId)
                .IsUnique();

            entity.Property(e => e.Descricao)
                .HasMaxLength(500);

            entity.Property(e => e.LogoUrl)
                .HasMaxLength(500);

            entity.Property(e => e.CapaUrl)
                .HasMaxLength(500);

            entity.Property(e => e.Instagram)
                .HasMaxLength(200);

            entity.Property(e => e.WhatsApp)
                .HasMaxLength(20);

            entity.Property(e => e.CorPrimaria)
                .HasMaxLength(10)
                .HasDefaultValue("#C89B3C");

            entity.HasOne(e => e.Empresa)
                .WithOne()
                .HasForeignKey<Perfil>(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        #endregion

        #region Produto

        modelBuilder.Entity<Produto>(entity =>
        {
            entity.ToTable("Produtos");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nome)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(e => e.CodigoInterno)
                .HasMaxLength(100);

            entity.Property(e => e.Custo)
                .HasPrecision(18, 2);

            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("NOW()");

            entity.Property(e => e.QuantidadeEstoque)
                .HasDefaultValue(0);

            entity.HasIndex(e => e.EmpresaId);

            entity.HasOne(e => e.Empresa)
                .WithMany(e => e.Produtos)
                .HasForeignKey(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        #endregion

        #region MovimentacaoEstoque

        modelBuilder.Entity<MovimentacaoEstoque>(entity =>
        {
            entity.ToTable("MovimentacoesEstoque");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.DataMovimentacao)
                .HasDefaultValueSql("NOW()");

            entity.HasIndex(e => new { e.EmpresaId, e.ProdutoId });

            entity.Property(e => e.Observacao)
                .HasMaxLength(500);

            entity.Property(e => e.Tipo)
              .HasConversion<int>()
              .IsRequired();

            entity.HasOne(e => e.Empresa)
                .WithMany()
                .HasForeignKey(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Produto)
                .WithMany(p => p.Movimentacoes)
                .HasForeignKey(e => e.ProdutoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        #endregion

        #region FuncionarioDisponibilidade

        modelBuilder.Entity<FuncionarioDisponibilidade>(entity =>
        {
            entity.ToTable("FuncionarioDisponibilidade");

            entity.HasKey(e => e.Id);

            entity.HasIndex(e => new { e.EmpresaId, e.FuncionarioId });

            entity.HasOne(e => e.Funcionario)
                .WithMany(f => f.Disponibilidades)
                .HasForeignKey(e => e.FuncionarioId);

            entity.HasOne(e => e.Empresa)
                .WithMany()
                .HasForeignKey(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        #endregion

        #region FidelidadeCliente

        modelBuilder.Entity<FidelidadeCliente>(entity =>
        {
            entity.ToTable("FidelidadesCliente");

            entity.HasKey(e => e.Id);

            entity.HasIndex(e => new { e.EmpresaId, e.ClienteId, e.ServicoId });

            entity.HasOne(e => e.Empresa)
                .WithMany()
                .HasForeignKey(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Cliente)
                .WithMany(c => c.Fidelidades)
                .HasForeignKey(e => e.ClienteId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.DataUltimaAtualizacao)
               .HasDefaultValueSql("NOW()");

            entity.Property(x => x.QuantidadeAtual)
                .HasDefaultValue(0)
                .IsRequired();

            entity.Property(x => x.PremioDisponivel)
                .HasDefaultValue(false)
                .IsRequired();

            entity.HasOne(e => e.Servico)
                .WithMany()
                .HasForeignKey(e => e.ServicoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        #endregion

        #region RegraFidelidade

        modelBuilder.Entity<RegraFidelidade>(entity =>
        {
            entity.ToTable("RegrasFidelidade");

            entity.HasKey(e => e.Id);

            entity.HasIndex(e => new { e.EmpresaId, e.ServicoId });

            entity.HasOne(e => e.Empresa)
                .WithMany()
                .HasForeignKey(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.DataCriacao)
               .HasDefaultValueSql("NOW()");

            entity.Property(x => x.QuantidadeNecessaria)
    .IsRequired();

            entity.Property(x => x.Ativa)
             .HasDefaultValue(true)
             .IsRequired();

            entity.HasOne(e => e.Servico)
                .WithMany()
                .HasForeignKey(e => e.ServicoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        #endregion

        #region Plano

        modelBuilder.Entity<Plano>(entity =>
        {
            entity.ToTable("Planos");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.PrecoMensal)
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(e => e.TrialDias)
                .HasColumnType("integer")
                .HasDefaultValue(7);

            entity.Property(e => e.LimiteFuncionarios)
                .HasColumnType("integer");

            entity.Property(e => e.LimiteServicos)
                .HasColumnType("integer");

            entity.Property(e => e.LimiteAgendamentosMes)
                .HasColumnType("integer");

            entity.Property(e => e.PermiteRelatorios)
                .HasColumnType("boolean")
                .HasDefaultValue(false);

            entity.Property(e => e.PermiteWhatsapp)
                .HasColumnType("boolean")
                .HasDefaultValue(false);

            entity.Property(e => e.Ativo)
                .HasColumnType("boolean")
                .HasDefaultValue(true)
                .IsRequired();
        });

        #endregion

        #region Assinatura

        modelBuilder.Entity<Assinatura>(entity =>
        {
            entity.ToTable("Assinaturas");

            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.EmpresaId)
                .IsUnique();

            entity.Property(e => e.DataInicio)
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            entity.Property(e => e.DataFim);

            entity.Property(e => e.ProximaCobranca)
                .IsRequired();

            entity.Property(e => e.Status)
                .HasConversion<int>()
                .IsRequired();

            entity.Property(e => e.SubscriptionId)
                .HasMaxLength(200);

            entity.Property(e => e.CustomerId)
                .HasMaxLength(200);

            entity.HasOne(e => e.Empresa)
                .WithOne(e => e.Assinatura)
                .HasForeignKey<Assinatura>(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Plano)
                .WithMany()
                .HasForeignKey(e => e.PlanoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        #endregion

        #region Pagamento

        modelBuilder.Entity<Pagamento>(entity =>
        {
            entity.ToTable("Pagamentos");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Valor)
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(e => e.DataPagamento)
                .HasDefaultValueSql("NOW()");

            entity.Property(e => e.Metodo)
                .HasConversion<int>()
                .IsRequired();

            entity.Property(e => e.Status)
                .HasConversion<int>()
                .IsRequired();

            entity.Property(x => x.PaymentId)
                .HasMaxLength(120);

            entity.Property(x => x.SubscriptionId)
                .HasMaxLength(120);

            entity.Property(x => x.DataCriacao)
                .IsRequired();

            entity.Property(e => e.PaymentId)
                .HasMaxLength(200);

            entity.HasIndex(e => e.EmpresaId);

            entity.HasIndex(x => x.PaymentId);

            entity.HasIndex(x => x.SubscriptionId);

            entity.HasOne<Empresa>()
                .WithMany()
                .HasForeignKey(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        #endregion

        #region Webhook

        modelBuilder.Entity<Webhook>(entity =>
        {
            entity.ToTable("Webhooks");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Evento)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.PaymentId)
                .HasMaxLength(200);

            entity.Property(e => e.SubscriptionId)
                .HasMaxLength(200);

            entity.Property(e => e.Valor)
                .HasPrecision(18, 2);

            entity.Property(e => e.Payload)
                .HasColumnType("text")
                .IsRequired();

            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            entity.HasIndex(e => e.PaymentId);
            entity.HasIndex(e => e.SubscriptionId);
        });

        #endregion
    }
}