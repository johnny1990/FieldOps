using FieldOps.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FieldOps.Infrastructure.Persistence.Configurations
{
    public class FieldOperationConfiguration : IEntityTypeConfiguration<FieldOperation>
    {
        public void Configure(EntityTypeBuilder<FieldOperation> builder)
        {
            builder.ToTable("FieldOperations");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.StartedAt).IsRequired();
            builder.Property(x => x.CompletedAt);
            builder.Property(x => x.CancelledAt);
            builder.Property(x => x.Notes).HasMaxLength(2000);

            builder.Property(x => x.Status)
                .HasConversion<int>()
                .IsRequired();

            builder.HasIndex(x => x.ServiceOrderId);
            builder.HasIndex(x => x.EmployeeId);
            builder.HasIndex(x => x.Status);

            builder.HasOne<ServiceOrder>()
                .WithMany()
                .HasForeignKey(x => x.ServiceOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Employee>()
                .WithMany()
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
