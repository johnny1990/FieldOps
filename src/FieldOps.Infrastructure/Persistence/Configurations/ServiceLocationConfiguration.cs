using FieldOps.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FieldOps.Infrastructure.Persistence.Configurations
{
    public class ServiceLocationConfiguration : IEntityTypeConfiguration<ServiceLocation>
    {
        public void Configure(EntityTypeBuilder<ServiceLocation> builder)
        {
            builder.ToTable("ServiceLocations");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
            builder.Property(x => x.AddressLine1).HasMaxLength(200).IsRequired();
            builder.Property(x => x.AddressLine2).HasMaxLength(200);
            builder.Property(x => x.City).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Region).HasMaxLength(100);
            builder.Property(x => x.PostalCode).HasMaxLength(20);
            builder.Property(x => x.Country).HasMaxLength(100).IsRequired();
            builder.Property(x => x.SiteContactName).HasMaxLength(150);
            builder.Property(x => x.SiteContactPhone).HasMaxLength(30);

            builder.HasIndex(x => x.CustomerId);

            builder.HasOne<Customer>()
                .WithMany()
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
