using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Sistema_Ventas_Vehiculos.Models.Configurations
{
    public class CustomerConfig : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).ValueGeneratedOnAdd();
            builder.Property(c => c.FullName).HasColumnType("varchar(100)");
            builder.Property(c => c.Email).HasColumnType("varchar");
            builder.Property(c => c.Phone).HasColumnType("varchar");
            builder.Property(c => c.DocumentNumber).HasColumnType("varchar(20)");
            builder.Property(v => v.CreatedAt).HasColumnType("datetime");
        }
    }
}
