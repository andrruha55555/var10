using ekz.Models;
using Microsoft.EntityFrameworkCore;

namespace ekz.Context
{
    public class pccontext : DbContext
    {
        public DbSet<pc> pc { get; set; }
        public pccontext()
        {
            Database.EnsureCreated();
            pc.Load();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(Connection.Config.connect, Connection.Config.version);
        }
    }
}
