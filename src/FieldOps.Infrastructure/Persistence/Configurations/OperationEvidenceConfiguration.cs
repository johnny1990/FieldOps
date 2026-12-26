using FieldOps.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FieldOps.Infrastructure.Persistence.Configurations
{
    public class OperationEvidenceConfiguration : IEntityTypeConfiguration<OperationEvidence>
    {
        public void Configure(EntityTypeBuilder<OperationEvidence> builder)
        {
            builder.ToTable("OperationEvidence");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.EvidenceType)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.FileName).HasMaxLength(255).IsRequired();
            builder.Property(x => x.ContentType).HasMaxLength(150).IsRequired();
            builder.Property(x => x.FileSizeBytes).IsRequired();
            builder.Property(x => x.StorageReference).HasMaxLength(500).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(500);
            builder.Property(x => x.CapturedAt).IsRequired();
            builder.Property(x => x.IsActive).IsRequired();

            builder.HasIndex(x => x.FieldOperationId);

            builder.HasOne<FieldOperation>()
                .WithMany()
                .HasForeignKey(x => x.FieldOperationId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
