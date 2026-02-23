using Microsoft.EntityFrameworkCore;
using Sistema_Ventas_Vehiculos.Models;
using System.Reflection;

namespace Sistema_Ventas_Vehiculos.DatabaseContext
{
    public class VentasDbContext:DbContext
    {
        public VentasDbContext(DbContextOptions options) : base(options)
        {
            
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

    }
}
