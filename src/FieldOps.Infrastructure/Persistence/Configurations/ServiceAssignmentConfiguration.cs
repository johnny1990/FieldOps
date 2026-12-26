using FieldOps.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FieldOps.Infrastructure.Persistence.Configurations
{
    public class ServiceAssignmentConfiguration : IEntityTypeConfiguration<ServiceAssignment>
    {
        public void Configure(EntityTypeBuilder<ServiceAssignment> builder)
        {
            builder.ToTable("ServiceAssignments");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.AssignedAt).IsRequired();

            builder.Property(x => x.Status)
                .HasConversion<int>()
                .IsRequired();

            builder.HasIndex(x => x.ServiceOrderId);
            builder.HasIndex(x => x.EmployeeId);
            builder.HasIndex(x => x.VehicleId);

            builder.HasOne<ServiceOrder>()
                .WithMany()
                .HasForeignKey(x => x.ServiceOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Employee>()
                .WithMany()
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Vehicle>()
                .WithMany()
                .HasForeignKey(x => x.VehicleId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
