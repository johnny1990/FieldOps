using FieldOps.Domain.Common;
using FieldOps.Domain.Enums;

namespace FieldOps.Domain.Entities
{
    public class FieldOperation : BaseEntity
    {
        public Guid ServiceOrderId { get; private set; }
        public Guid EmployeeId { get; private set; }

        public DateTimeOffset StartedAt { get; private set; }
        public DateTimeOffset? CompletedAt { get; private set; }
        public DateTimeOffset? CancelledAt { get; private set; }

        public string? Notes { get; private set; }

        public FieldOperationStatus Status { get; private set; }
            = FieldOperationStatus.InProgress;

        private FieldOperation() { }

        public FieldOperation(
            Guid serviceOrderId,
            Guid employeeId,
            DateTimeOffset? startedAt = null,
            string? notes = null)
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

            var normalizedNotes = NormalizeNotes(notes);

            ServiceOrderId = serviceOrderId;
            EmployeeId = employeeId;
            StartedAt = startedAt ?? DateTimeOffset.UtcNow;
            Notes = normalizedNotes;
        }

        public void UpdateNotes(string? notes)
        {
            EnsureInProgress();

            Notes = NormalizeNotes(notes);
        }

        public void Complete(DateTimeOffset? completedAt = null)
        {
            EnsureInProgress();

            var completionTime = completedAt ?? DateTimeOffset.UtcNow;

            if (completionTime < StartedAt)
            {
                throw new ArgumentException(
                    "Completion time cannot be earlier than start time.",
                    nameof(completedAt));
            }

            CompletedAt = completionTime;
            Status = FieldOperationStatus.Completed;
        }

        public void Cancel(DateTimeOffset? cancelledAt = null)
        {
            EnsureInProgress();

            var cancellationTime = cancelledAt ?? DateTimeOffset.UtcNow;

            if (cancellationTime < StartedAt)
            {
                throw new ArgumentException(
                    "Cancellation time cannot be earlier than start time.",
                    nameof(cancelledAt));
            }

            CancelledAt = cancellationTime;
            Status = FieldOperationStatus.Cancelled;
        }

        private void EnsureInProgress()
        {
            if (Status != FieldOperationStatus.InProgress)
            {
                throw new InvalidOperationException(
                    "Only in-progress operations can be modified or transitioned.");
            }
        }

        private static string? NormalizeNotes(string? notes)
        {
            if (string.IsNullOrWhiteSpace(notes))
                return null;

            notes = notes.Trim();

            if (notes.Length > 2000)
            {
                throw new ArgumentException(
                    "Notes cannot exceed 2000 characters.", nameof(notes));
            }

            return notes;
        }
    }
}
