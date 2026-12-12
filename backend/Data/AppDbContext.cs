using Microsoft.EntityFrameworkCore;
using Backend.Models;
using Backend.Enums;

namespace Backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<Cliente> Clientes { get; set; }

        public DbSet<Contato> Contatos { get; set; }

        public DbSet<Endereco> Enderecos { get; set; }

        public DbSet<Veiculo> Veiculos { get; set; }

        public DbSet<Agendamento> Agendamentos { get; set; }

        public DbSet<OrdemServico> OrdemServicos { get; set; }

        public DbSet<Estoque> Estoques { get; set; }

        public DbSet<Fornecedor> Fornecedores { get; set; }

        public DbSet<Funcionario> Funcionarios { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Configuracao> Configuracoes { get; set; }

        public DbSet<Pagamento> Pagamentos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

           /* modelBuilder.Entity<Configuracao>().HasData(
        new Configuracao
        {
            Id = 1,
            EstoqueMinimo = 15,
            EstoqueReposicao = 30,
            EstoqueCritico = 10,
            NotificacaoAgendamento = true,
            NotificacaoOrdemServico = true,
            NotificacaoEstoqueBaixo = true,
            NotificacaoWhatsapp = true
        }
    );*/

            modelBuilder.Entity<Pagamento>()
                .HasOne(p => p.OrdemServico)
                .WithMany()
                .HasForeignKey(p => p.OrdemServicoId)
                .OnDelete(DeleteBehavior.Cascade);
            
            modelBuilder.Entity<Pagamento>()
                .Property(p => p.Valor)
                .HasPrecision(18, 2);
                
            modelBuilder.Entity<Contato>()
                .HasIndex(c => c.Cpf)
                .IsUnique();

            modelBuilder.Entity<Contato>()
                .HasIndex(c => c.Cnpj)
                .IsUnique();
                
            modelBuilder.Entity<Cliente>()
                .HasOne(c => c.Contato)
                .WithOne(c => c.Cliente)
                .HasForeignKey<Cliente>(c => c.ContatoId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Cliente>()
                .HasOne(c => c.Endereco)
                .WithOne(e => e.Cliente)
                .HasForeignKey<Cliente>(c => c.EnderecoId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Veiculo>()
                .HasOne(v => v.Cliente)
                .WithMany(c => c.Veiculos)
                .HasForeignKey(v => v.ClienteId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Agendamento>()
                .HasOne(a => a.Cliente)
                .WithMany(c => c.Agendamentos)
                .HasForeignKey(a => a.ClienteId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<OrdemServico>()
                .HasOne(o => o.Cliente)
                .WithMany(c => c.OrdemServicos)
                .HasForeignKey(o => o.ClienteId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Agendamento>()
                .HasOne(a => a.Veiculo)
                .WithMany(v => v.Agendamentos)
                .HasForeignKey(a => a.VeiculoId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<OrdemServico>()
                .HasOne(o => o.Veiculo)
                .WithMany(v => v.OrdemServicos)
                .HasForeignKey(o => o.VeiculoId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Endereco>()
                .Property(e => e.Estado)
                .HasConversion<string>();

            modelBuilder.Entity<Veiculo>()
                .Property(v => v.TipoVeiculo)
                .HasConversion<string>();


            modelBuilder.Entity<OrdemServico>()
                .Property(o => o.StatusOrdem)
                .HasConversion<string>();

            modelBuilder.Entity<Agendamento>()
                .Property(o => o.StatusAgendamento)
                .HasConversion<string>();


            modelBuilder.Entity<Estoque>()
                .HasOne(e => e.Fornecedor)
                .WithMany(f => f.Estoques)
                .HasForeignKey(e => e.FornecedorId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Fornecedor>()
                .HasOne(f => f.Contato)
                .WithMany()
                .HasForeignKey(f => f.ContatoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Fornecedor>()
                .HasOne(f => f.Endereco)
                .WithMany()
                .HasForeignKey(f => f.EnderecoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Funcionario>()
                .Property(f => f.Cargo);

            modelBuilder.Entity<Funcionario>()
                .HasOne(f => f.Contato)
                .WithOne(c => c.Funcionario)
                .HasForeignKey<Funcionario>(f => f.ContatoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Funcionario>()
                .HasOne(f => f.Endereco)
                .WithMany()
                .HasForeignKey(f => f.EnderecoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Funcionario>()
                .HasMany(f => f.OrdemServicos)
                .WithOne(o => o.Funcionario)
                .HasForeignKey(o => o.FuncionarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Estoque>()
                .Property(e => e.PrecoUnitarioPeca)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrdemServico>()
                .Property(o => o.ValorTotalOrdem)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("Usuarios");

                entity.HasKey(e => e.UsuarioId);

                entity.Property(e => e.UsuarioId)
                    .HasColumnName("usuario_id");

                entity.Property(e => e.NomeUsuario)
                    .HasColumnName("nome_usuario");

                entity.Property(e => e.SenhaHash)
                    .HasColumnName("senha_hash");

                entity.Property(e => e.Ativo)
                    .HasColumnName("ativo");
            });

            modelBuilder.Entity<Funcionario>(entity =>
            {
                entity.ToTable("funcionario");

                entity.HasKey(e => e.FuncionarioId);

                entity.Property(e => e.FuncionarioId)
                    .HasColumnName("funcionario_id");

                entity.Property(e => e.UsuarioId)
                    .HasColumnName("usuario_id");
            });

            modelBuilder.Entity<Funcionario>()
                .HasOne(f => f.Usuario)
                .WithOne(u => u.Funcionario)
                .HasForeignKey<Funcionario>(f => f.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Contato>().HasData(
                new Contato
                {
                    ContatoId = 1,
                    Telefone = "996716263",
                    Email = "bividal.vidal.arruda@gmail.com.com"
                }
            );

            modelBuilder.Entity<Endereco>().HasData(
                new Endereco
                {
                    EnderecoId = 1,
                    Rua = "Rua Principal",
                    Numero = 1020,
                    Cidade = "Dourados",
                    Estado = Estado.ms,
                    Cep = "79760-000"
                }
            );

            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    UsuarioId = 1,
                    NomeUsuario = "admin",
                    SenhaHash = "$2a$11$jIvNwLo7NL9Dc8x82SxIY.HGh3Zdj1x9m3T6swaHodSn7TELSUUV6",
                    Ativo = true,
                    PrimeiroAcesso = false
                }
            );

            modelBuilder.Entity<Funcionario>().HasData(
                new Funcionario
                {
                    FuncionarioId = 1,
                    Nome = "Administrador",
                    Cargo = CargoFuncionario.Administrador,
                    UsuarioId = 1,
                    ContatoId = 1,
                    EnderecoId = 1
                }
            );

        }

    }

}
