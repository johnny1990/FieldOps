
using FieldOps.Domain.Common;
using FieldOps.Domain.Enums;

namespace FieldOps.Domain.Entities
{
    public class ServiceOrder : BaseEntity
    {
        public Guid CustomerId { get; private set; }

        public Guid ServiceLocationId { get; private set; }

        public string OrderNumber { get; private set; } = string.Empty;

        public string Description { get; private set; } = string.Empty;

        public DateTimeOffset? ScheduledStart { get; private set; }

        public ServiceOrderStatus Status { get; private set; }
            = ServiceOrderStatus.Draft;

        private ServiceOrder()
        {
        }

        public ServiceOrder(
            Guid customerId,
            Guid serviceLocationId,
            string orderNumber,
            string description)
        {
            if (customerId == Guid.Empty)
                throw new ArgumentException(
                    "Customer ID is required.", nameof(customerId));

            if (serviceLocationId == Guid.Empty)
                throw new ArgumentException(
                    "Service location ID is required.", nameof(serviceLocationId));

            CustomerId = customerId;
            ServiceLocationId = serviceLocationId;

            SetOrderNumber(orderNumber);
            SetDescription(description);
        }

        public void UpdateDetails(
            string orderNumber,
            string description)
        {
            EnsureNotStartedOrFinished();

            SetOrderNumber(orderNumber);
            SetDescription(description);
        }

        public void Schedule(DateTimeOffset scheduledStart)
        {
            if (Status != ServiceOrderStatus.Draft &&
                Status != ServiceOrderStatus.Scheduled)
            {
                throw new InvalidOperationException(
                    "Only draft or scheduled orders can be scheduled.");
            }

            ScheduledStart = scheduledStart;
            Status = ServiceOrderStatus.Scheduled;
        }

        public void Start()
        {
            if (Status != ServiceOrderStatus.Scheduled)
            {
                throw new InvalidOperationException(
                    "Only scheduled orders can be started.");
            }

            Status = ServiceOrderStatus.InProgress;
        }

        public void Complete()
        {
            if (Status != ServiceOrderStatus.InProgress)
            {
                throw new InvalidOperationException(
                    "Only in-progress orders can be completed.");
            }

            Status = ServiceOrderStatus.Completed;
        }

        public void Cancel()
        {
            if (Status == ServiceOrderStatus.Completed ||
                Status == ServiceOrderStatus.Cancelled)
            {
                throw new InvalidOperationException(
                    "Completed or cancelled orders cannot be cancelled.");
            }

            Status = ServiceOrderStatus.Cancelled;
        }

        private void EnsureNotStartedOrFinished()
        {
            if (Status == ServiceOrderStatus.InProgress ||
                Status == ServiceOrderStatus.Completed ||
                Status == ServiceOrderStatus.Cancelled)
            {
                throw new InvalidOperationException(
                    "Order details cannot be updated in the current status.");
            }
        }

        private void SetOrderNumber(string orderNumber)
        {
            if (string.IsNullOrWhiteSpace(orderNumber))
                throw new ArgumentException(
                    "Order number is required.", nameof(orderNumber));

            orderNumber = orderNumber.Trim();

            if (orderNumber.Length > 50)
                throw new ArgumentException(
                    "Order number cannot exceed 50 characters.",
                    nameof(orderNumber));

            OrderNumber = orderNumber.ToUpperInvariant();
        }

        private void SetDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException(
                    "Description is required.", nameof(description));

            description = description.Trim();

            if (description.Length > 1000)
                throw new ArgumentException(
                    "Description cannot exceed 1000 characters.",
                    nameof(description));

            Description = description;
        }
    }
}
