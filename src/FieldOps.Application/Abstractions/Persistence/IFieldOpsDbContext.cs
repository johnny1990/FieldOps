using FieldOps.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FieldOps.Application.Abstractions.Persistence
{
    public interface IFieldOpsDbContext
    {
        DbSet<Customer> Customers { get; }
        DbSet<ServiceLocation> ServiceLocations { get; }
        DbSet<ServiceOrder> ServiceOrders { get; }
        DbSet<Employee> Employees { get; }
        DbSet<Vehicle> Vehicles { get; }
        DbSet<ServiceAssignment> ServiceAssignments { get; }
        DbSet<FieldOperation> FieldOperations { get; }
        DbSet<OperationEvidence> OperationEvidence { get; }
        DbSet<OperationMeasurement> OperationMeasurements { get; }
        DbSet<CustomerSignOff> CustomerSignOffs { get; }

        Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default);
    }
}
