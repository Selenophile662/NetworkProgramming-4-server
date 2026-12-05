using Microsoft.EntityFrameworkCore;
using NetworkProgramming_4_server.Entities;

namespace NetworkProgramming_4_server.DataAccess
{
    public class FakeApiDBContext : DbContext
    {
        public DbSet<Product> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Data Source=DESKTOP-I01LSI5;" +
                "Initial Catalog=FakeApiDB;" +
                "Integrated Security=True;" +
                "TrustServerCertificate=True;");
        }
    }
}