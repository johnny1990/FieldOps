using FieldOps.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using FieldOps.Application.Abstractions.Persistence;

namespace FieldOps.Infrastructure.Persistence
{
    public class FieldOpsDbContext(DbContextOptions<FieldOpsDbContext> options)
    : DbContext(options), IFieldOpsDbContext
    {
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<ServiceLocation> ServiceLocations => Set<ServiceLocation>();
        public DbSet<ServiceOrder> ServiceOrders => Set<ServiceOrder>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Vehicle> Vehicles => Set<Vehicle>();
        public DbSet<ServiceAssignment> ServiceAssignments => Set<ServiceAssignment>();
        public DbSet<FieldOperation> FieldOperations => Set<FieldOperation>();
        public DbSet<OperationEvidence> OperationEvidence => Set<OperationEvidence>();
        public DbSet<OperationMeasurement> OperationMeasurements => Set<OperationMeasurement>();
        public DbSet<CustomerSignOff> CustomerSignOffs => Set<CustomerSignOff>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(FieldOpsDbContext).Assembly);
        }
    }
}
