using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Senac.Biblioteca
{
    public class SenacBibliotecadb:DbContext
    {

        public DbSet<Login> Login { get; set; }
        public DbSet<LivrosDisponiveis> Livros { get; set; }
        public DbSet<AposLogin> AposLogin { get; set; }
        public DbSet<CriarConta> CriarConta { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql("Server=(localdb)\\mssqllocaldb;Database=SenacBibliotecaDB;Trusted_Connection=True;");
        }
    }
}
