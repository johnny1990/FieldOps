using FieldOps.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FieldOps.Infrastructure.Persistence.Configurations
{
    public class CustomerSignOffConfiguration : IEntityTypeConfiguration<CustomerSignOff>
    {
        public void Configure(EntityTypeBuilder<CustomerSignOff> builder)
        {
            builder.ToTable("CustomerSignOffs");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.SignerName).HasMaxLength(150).IsRequired();
            builder.Property(x => x.SignerEmail).HasMaxLength(256);
            builder.Property(x => x.SignatureStorageReference)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(x => x.SignedAt).IsRequired();
            builder.Property(x => x.Notes).HasMaxLength(1000);
            builder.Property(x => x.IsActive).IsRequired();

            // One customer sign-off per field operation.
            builder.HasIndex(x => x.FieldOperationId).IsUnique();

            builder.HasOne<FieldOperation>()
                .WithMany()
                .HasForeignKey(x => x.FieldOperationId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
