using Microsoft.EntityFrameworkCore;
using AttCadastro.Models;

namespace AttCadastro.Context
{
    public class AgendaContext : DbContext
    {
        public AgendaContext(DbContextOptions<AgendaContext> options) : base(options)
        {
        }

        public DbSet<Pessoa> Pessoas { get; set; }
    }
}
