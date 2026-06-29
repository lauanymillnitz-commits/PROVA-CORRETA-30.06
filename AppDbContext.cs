using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using  AULA_26._06.Models;
using  AULA_26._06.Data;
using Microsoft.EntityFrameworkCore;

namespace AULA_26._06.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        // Representa a tabela "Historico" na base de dados
        public DbSet<RegistroBancada> Historico { get; set; }
    }
}