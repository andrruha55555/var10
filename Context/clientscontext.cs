using Microsoft.EntityFrameworkCore;
using ekz.Models;
namespace ekz.Context
{
    public class clientscontext : DbContext
    {
        public DbSet<clients> clients { get; set; }
        public clientscontext() 
        {
            Database.EnsureCreated();
            clients.Load();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(Connection.Config.connect, Connection.Config.version);
        }
    }
}
