using AdocaoPet.Models;
using AdocaoPet.Models.Enuns;
using Microsoft.EntityFrameworkCore;

namespace AdocaoPet.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<Usuario> TB_USUARIOS { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>().ToTable("TB_USUARIOS");

            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    Id = 1,
                    Nome = "Lucas",
                    Email = "Lucas@email.com",
                    Cpf = "12345678901",
                    Telefone = "11999990001",
                    Cidade = "São Paulo",
                    DataCadastro = new DateTime(2025, 1, 10),
                    TipoUsuario = TipoUsuarioEnum.Adotante
                },
                new Usuario
                {
                    Id = 2,
                    Nome = "Vinicius",
                    Email = "Vinicius@email.com",
                    Cpf = "10987654321",
                    Telefone = "11999990002",
                    Cidade = "Campinas",
                    DataCadastro = new DateTime(2025, 2, 15),
                    TipoUsuario = TipoUsuarioEnum.Doador
                },
                new Usuario
                {
                    Id = 3,
                    Nome = "Guilherme",
                    Email = "Guilherme@email.com",
                    Cpf = "11122233344",
                    Telefone = "11999990003",
                    Cidade = "Santos",
                    DataCadastro = new DateTime(2025, 3, 20),
                    TipoUsuario = TipoUsuarioEnum.Administrador
                }
            );
        }
    }
}