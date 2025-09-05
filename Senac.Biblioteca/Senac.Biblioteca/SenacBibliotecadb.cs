using Microsoft.EntityFrameworkCore;
using Senac.Biblioteca;

public class SenacBibliotecadb : DbContext
{
    public DbSet<Livro> Livros { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }

    public DbSet<Emprestimo>  Emprestimos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseMySql(
                "server=localhost;database=biblioteca;user=root;password=",
                new MySqlServerVersion(new Version(8, 0, 29)) // ajuste a versão do seu MySQL
            );
        }
    }
}
