using FieldOps.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FieldOps.Infrastructure.Persistence.Configurations
{
    public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
    {
        public void Configure(EntityTypeBuilder<Vehicle> builder)
        {
            builder.ToTable("Vehicles");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.RegistrationNumber)
                .HasMaxLength(20)
                .IsRequired();

            builder.HasIndex(x => x.RegistrationNumber).IsUnique();

            builder.Property(x => x.Make).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Model).HasMaxLength(100).IsRequired();
            builder.Property(x => x.ManufacturingYear);
            builder.Property(x => x.IsActive).IsRequired();
        }
    }
}
