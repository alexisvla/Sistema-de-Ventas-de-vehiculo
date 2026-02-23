using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Sistema_Ventas_Vehiculos.Models.Configurations
{
    public class SaleConfig : IEntityTypeConfiguration<Sale>
    {
        public void Configure(EntityTypeBuilder<Sale> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).ValueGeneratedOnAdd();
            builder.Property(s => s.VehiculeId);
            builder.Property(s => s.CustomerId);
            builder.Property(s => s.SalePrice).HasColumnType("decimal(18,2)");
            builder.Property(s => s.SaleDate).HasColumnType("datetime");

            builder.HasOne(s => s.Customer).WithMany(c => c.Sales).HasForeignKey(s => s.CustomerId);
            builder.HasOne(c => c.Vehicle).WithOne(c => c.sale).HasForeignKey<Sale>(s => s.VehiculeId);
        }
    }
}
