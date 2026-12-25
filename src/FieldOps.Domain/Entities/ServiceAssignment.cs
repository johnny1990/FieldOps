using FieldOps.Domain.Common;
using FieldOps.Domain.Enums;

namespace FieldOps.Domain.Entities
{
    public class ServiceAssignment : BaseEntity
    {
        public Guid ServiceOrderId { get; private set; }
        public Guid EmployeeId { get; private set; }
        public Guid? VehicleId { get; private set; }

        public DateTimeOffset AssignedAt { get; private set; }
        public DateTimeOffset? CancelledAt { get; private set; }

        public ServiceAssignmentStatus Status { get; private set; }
            = ServiceAssignmentStatus.Assigned;

        private ServiceAssignment() { }

        public ServiceAssignment(
            Guid serviceOrderId,
            Guid employeeId,
            Guid? vehicleId = null,
            DateTimeOffset? assignedAt = null)
        {
            if (serviceOrderId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Service order ID is required.", nameof(serviceOrderId));
            }

            if (employeeId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Employee ID is required.", nameof(employeeId));
            }

            if (vehicleId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Vehicle ID cannot be empty.", nameof(vehicleId));
            }

            ServiceOrderId = serviceOrderId;
            EmployeeId = employeeId;
            VehicleId = vehicleId;
            AssignedAt = assignedAt ?? DateTimeOffset.UtcNow;
        }

        public void Cancel(DateTimeOffset? cancelledAt = null)
        {
            if (Status == ServiceAssignmentStatus.Cancelled)
            {
                throw new InvalidOperationException(
                    "Assignment has already been cancelled.");
            }

            var cancellationTime = cancelledAt ?? DateTimeOffset.UtcNow;

            if (cancellationTime < AssignedAt)
            {
                throw new ArgumentException(
                    "Cancellation time cannot be earlier than assignment time.",
                    nameof(cancelledAt));
            }

            CancelledAt = cancellationTime;
            Status = ServiceAssignmentStatus.Cancelled;
        }
    }
}
