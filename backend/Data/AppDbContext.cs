using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Utilizador> Utilizadores => Set<Utilizador>();
    public DbSet<Refeicao> Refeicoes => Set<Refeicao>();
    public DbSet<Fila> Filas => Set<Fila>();
    public DbSet<Atendente> Atendentes => Set<Atendente>();
    public DbSet<Relatorio> Relatorios => Set<Relatorio>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Utilizador
        modelBuilder.Entity<Utilizador>(entity =>
        {
            entity.HasKey(e => e.IdUtilizador);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.TipoUsuario).HasDefaultValue("Cliente");
            entity.Property(e => e.Idioma).HasDefaultValue("pt");
            entity.Property(e => e.Tema).HasDefaultValue("light");
        });

        // Refeicao
        modelBuilder.Entity<Refeicao>(entity =>
        {
            entity.HasKey(e => e.IdRefeicao);
            entity.Property(e => e.Disponibilidade).HasDefaultValue(true);
        });

        // Fila
        modelBuilder.Entity<Fila>(entity =>
        {
            entity.HasKey(e => e.IdFila);
            entity.Property(e => e.Status).HasDefaultValue("aguardando");

            entity.HasOne(e => e.Cliente)
                .WithMany(u => u.FilasComoCliente)
                .HasForeignKey(e => e.IdCliente)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Refeicao)
                .WithMany(r => r.Filas)
                .HasForeignKey(e => e.IdRefeicao)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Atendente)
                .WithMany(a => a.Filas)
                .HasForeignKey(e => e.IdAtendente)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Atendente
        modelBuilder.Entity<Atendente>(entity =>
        {
            entity.HasKey(e => e.IdAtendente);
            entity.HasIndex(e => e.IdUtilizador).IsUnique();
            entity.HasOne(e => e.Utilizador)
                .WithOne(u => u.Atendente)
                .HasForeignKey<Atendente>(e => e.IdUtilizador)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Relatorio
        modelBuilder.Entity<Relatorio>(entity =>
        {
            entity.HasKey(e => e.IdRelatorio);
            entity.HasOne(e => e.Admin)
                .WithMany(u => u.RelatoriosComoAdmin)
                .HasForeignKey(e => e.IdAdmin)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Seed data - Default Admin
        modelBuilder.Entity<Utilizador>().HasData(new Utilizador
        {
            IdUtilizador = 1,
            Nome = "Administrador",
            Email = "admin@sistema.com",
            Senha = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            TipoUsuario = "Administrador",
            Idioma = "pt",
            Tema = "light",
            DataCriacao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });

        // Seed meals
        modelBuilder.Entity<Refeicao>().HasData(
            // Cafe da manha - comidas
            new Refeicao { IdRefeicao = 1, Nome = "Pao com Queijo", Descricao = "cafe_manha|comida", Preco = 150, Quantidade = 100, Disponibilidade = true },
            new Refeicao { IdRefeicao = 2, Nome = "Panquecas", Descricao = "cafe_manha|comida", Preco = 200, Quantidade = 50, Disponibilidade = true },
            new Refeicao { IdRefeicao = 3, Nome = "Omelete", Descricao = "cafe_manha|comida", Preco = 180, Quantidade = 80, Disponibilidade = true },
            new Refeicao { IdRefeicao = 4, Nome = "Sandes America", Descricao = "cafe_manha|comida", Preco = 250, Quantidade = 60, Disponibilidade = true },
            new Refeicao { IdRefeicao = 5, Nome = "Sandes Normal", Descricao = "cafe_manha|comida", Preco = 120, Quantidade = 100, Disponibilidade = true },
            new Refeicao { IdRefeicao = 6, Nome = "Sandes Mista", Descricao = "cafe_manha|comida", Preco = 150, Quantidade = 80, Disponibilidade = true },
            // Cafe da manha - bebidas
            new Refeicao { IdRefeicao = 7, Nome = "Cafe Puro", Descricao = "cafe_manha|bebida", Preco = 50, Quantidade = 200, Disponibilidade = true },
            new Refeicao { IdRefeicao = 8, Nome = "Cafe com Leite", Descricao = "cafe_manha|bebida", Preco = 80, Quantidade = 150, Disponibilidade = true },
            new Refeicao { IdRefeicao = 9, Nome = "Cha", Descricao = "cafe_manha|bebida", Preco = 60, Quantidade = 100, Disponibilidade = true },
            new Refeicao { IdRefeicao = 10, Nome = "Sumo", Descricao = "cafe_manha|bebida", Preco = 100, Quantidade = 100, Disponibilidade = true },
            new Refeicao { IdRefeicao = 11, Nome = "Leite", Descricao = "cafe_manha|bebida", Preco = 70, Quantidade = 100, Disponibilidade = true },
            new Refeicao { IdRefeicao = 12, Nome = "Agua", Descricao = "cafe_manha|bebida", Preco = 50, Quantidade = 200, Disponibilidade = true },
            // Almoco - comidas
            new Refeicao { IdRefeicao = 13, Nome = "Arroz de Forno Cremoso com Frango", Descricao = "almoco|comida", Preco = 500, Quantidade = 50, Disponibilidade = true },
            new Refeicao { IdRefeicao = 14, Nome = "Omelete de Forno com Espinafre", Descricao = "almoco|comida", Preco = 450, Quantidade = 40, Disponibilidade = true },
            new Refeicao { IdRefeicao = 15, Nome = "Macarrao ao Alho e Oleo com Brocolis e Cenoura", Descricao = "almoco|comida", Preco = 400, Quantidade = 60, Disponibilidade = true },
            // Almoco - bebidas
            new Refeicao { IdRefeicao = 16, Nome = "Agua", Descricao = "almoco|bebida", Preco = 50, Quantidade = 200, Disponibilidade = true },
            new Refeicao { IdRefeicao = 17, Nome = "Refrigerante", Descricao = "almoco|bebida", Preco = 120, Quantidade = 100, Disponibilidade = true },
            new Refeicao { IdRefeicao = 18, Nome = "Sumo", Descricao = "almoco|bebida", Preco = 100, Quantidade = 100, Disponibilidade = true }
        );
    }
}
