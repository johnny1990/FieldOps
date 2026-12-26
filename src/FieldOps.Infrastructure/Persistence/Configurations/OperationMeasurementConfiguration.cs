using FieldOps.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FieldOps.Infrastructure.Persistence.Configurations
{
    public class OperationMeasurementConfiguration : IEntityTypeConfiguration<OperationMeasurement>
    {
        public void Configure(EntityTypeBuilder<OperationMeasurement> builder)
        {
            builder.ToTable("OperationMeasurements");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Value).HasPrecision(18, 4);
            builder.Property(x => x.Unit).HasMaxLength(30).IsRequired();
            builder.Property(x => x.Notes).HasMaxLength(500);
            builder.Property(x => x.MeasuredAt).IsRequired();
            builder.Property(x => x.IsActive).IsRequired();

            builder.HasIndex(x => x.FieldOperationId);

            builder.HasOne<FieldOperation>()
                .WithMany()
                .HasForeignKey(x => x.FieldOperationId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
