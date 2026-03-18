using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ProjetoBanco.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Models.Login> Logins { get; set; }

        public DbSet<Models.Transacao> Transacoes { get; set; }

        public DbSet<Models.Cliente> Clientes { get; set; }
        public DbSet<Models.Conta> Contas { get; set; }


        
    }
}