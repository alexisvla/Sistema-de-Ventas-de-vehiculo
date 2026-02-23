using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Sistema_Ventas_Vehiculos.Models.Configurations
{
    public class VehicleConfig : IEntityTypeConfiguration<Vehicle>
    {
        public void Configure(EntityTypeBuilder<Vehicle> builder)
        {
            builder.HasKey(v => v.Id);
            builder.Property(v => v.Id).ValueGeneratedOnAdd();
            builder.Property(v => v.Brand).HasColumnType("varchar(100)");
            builder.Property(v => v.Model).HasColumnType("varchar(100)");
            builder.Property(v => v.Year);
            builder.Property(v => v.Price).HasColumnType("decimal(18,2)");
            builder.Property(v => v.VIN).HasColumnType("varchar(50)");
            builder.Property(v => v.IsAvailable).HasColumnType("bit");
            builder.Property(v => v.CreatedAt).HasColumnType("datetime");

        }
    }
}
