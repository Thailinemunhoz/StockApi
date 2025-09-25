using Microsoft.EntityFrameworkCore;
using StockApi.Domain.Entities;

namespace StockApi.Infrastructure
{
    public class AppDbContext : DbContext
    {
        private readonly IConfiguration _configuration;

        public AppDbContext(DbContextOptions<AppDbContext> options, IConfiguration configuration)
            : base(options)
        {
            _configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                optionsBuilder.UseNpgsql(connectionString);
            }
        }

        public DbSet<Product> Products { get; set; } = default!;
        public DbSet<Vehicle> Vehicles { get; set; } = default!;
    }
}
