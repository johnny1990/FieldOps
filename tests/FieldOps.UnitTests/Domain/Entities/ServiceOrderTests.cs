using FieldOps.Domain.Entities;
using FieldOps.Domain.Enums;
using NUnit.Framework;

namespace FieldOps.UnitTests.Domain.Entities
{
    public class ServiceOrderTests
    {
        private readonly Guid _customerId = Guid.NewGuid();
        private readonly Guid _serviceLocationId = Guid.NewGuid();

        private ServiceOrder CreateOrder()
        {
            return new ServiceOrder(
                _customerId,
                _serviceLocationId,
                " so-001 ",
                " Deliver equipment to customer site ");
        }

        [Test]
        public void Constructor_ShouldCreateDraftOrder()
        {
            // Act
            var order = CreateOrder();

            // Assert
            Assert.That(order.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(order.CustomerId, Is.EqualTo(_customerId));
            Assert.That(order.ServiceLocationId, Is.EqualTo(_serviceLocationId));
            Assert.That(order.OrderNumber, Is.EqualTo("SO-001"));
            Assert.That(order.Description, Is.EqualTo("Deliver equipment to customer site"));
            Assert.That(order.Status, Is.EqualTo(ServiceOrderStatus.Draft));
            Assert.That(order.ScheduledStart, Is.Null);
        }

        [Test]
        public void Constructor_ShouldThrow_WhenCustomerIdIsEmpty()
        {
            // Act
            var exception = Assert.Throws<ArgumentException>(() =>
                new ServiceOrder(
                    Guid.Empty,
                    _serviceLocationId,
                    "SO-001",
                    "Description"));

            // Assert
            Assert.That(exception!.ParamName, Is.EqualTo("customerId"));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenServiceLocationIdIsEmpty()
        {
            // Act
            var exception = Assert.Throws<ArgumentException>(() =>
                new ServiceOrder(
                    _customerId,
                    Guid.Empty,
                    "SO-001",
                    "Description"));

            // Assert
            Assert.That(exception!.ParamName, Is.EqualTo("serviceLocationId"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_ShouldThrow_WhenOrderNumberIsRequired(string? orderNumber)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new ServiceOrder(
                    _customerId,
                    _serviceLocationId,
                    orderNumber!,
                    "Description"));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenOrderNumberExceedsMaximumLength()
        {
            // Arrange
            var orderNumber = new string('A', 51);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new ServiceOrder(
                    _customerId,
                    _serviceLocationId,
                    orderNumber,
                    "Description"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_ShouldThrow_WhenDescriptionIsRequired(string? description)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new ServiceOrder(
                    _customerId,
                    _serviceLocationId,
                    "SO-001",
                    description!));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenDescriptionExceedsMaximumLength()
        {
            // Arrange
            var description = new string('A', 1001);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new ServiceOrder(
                    _customerId,
                    _serviceLocationId,
                    "SO-001",
                    description));
        }

        [Test]
        public void Schedule_ShouldSetScheduledStartAndStatus()
        {
            // Arrange
            var order = CreateOrder();
            var scheduledStart = new DateTimeOffset(2027, 1, 15, 9, 0, 0, TimeSpan.Zero);

            // Act
            order.Schedule(scheduledStart);

            // Assert
            Assert.That(order.Status, Is.EqualTo(ServiceOrderStatus.Scheduled));
            Assert.That(order.ScheduledStart, Is.EqualTo(scheduledStart));
        }

        [Test]
        public void Schedule_ShouldAllowRescheduling()
        {
            // Arrange
            var order = CreateOrder();
            var originalStart = new DateTimeOffset(2027, 1, 15, 9, 0, 0, TimeSpan.Zero);
            var newStart = new DateTimeOffset(2027, 1, 16, 10, 0, 0, TimeSpan.Zero);

            order.Schedule(originalStart);

            // Act
            order.Schedule(newStart);

            // Assert
            Assert.That(order.Status, Is.EqualTo(ServiceOrderStatus.Scheduled));
            Assert.That(order.ScheduledStart, Is.EqualTo(newStart));
        }

        [Test]
        public void Schedule_ShouldThrow_WhenOrderIsInProgress()
        {
            // Arrange
            var order = CreateOrder();
            order.Schedule(DateTimeOffset.UtcNow);
            order.Start();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                order.Schedule(DateTimeOffset.UtcNow.AddDays(1)));
        }

        [Test]
        public void Start_ShouldChangeStatusToInProgress()
        {
            // Arrange
            var order = CreateOrder();
            order.Schedule(DateTimeOffset.UtcNow);

            // Act
            order.Start();

            // Assert
            Assert.That(order.Status, Is.EqualTo(ServiceOrderStatus.InProgress));
        }

        [Test]
        public void Start_ShouldThrow_WhenOrderIsNotScheduled()
        {
            // Arrange
            var order = CreateOrder();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => order.Start());
        }

        [Test]
        public void Complete_ShouldChangeStatusToCompleted()
        {
            // Arrange
            var order = CreateOrder();
            order.Schedule(DateTimeOffset.UtcNow);
            order.Start();

            // Act
            order.Complete();

            // Assert
            Assert.That(order.Status, Is.EqualTo(ServiceOrderStatus.Completed));
        }

        [Test]
        public void Complete_ShouldThrow_WhenOrderIsNotInProgress()
        {
            // Arrange
            var order = CreateOrder();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => order.Complete());
        }

        [TestCase(ServiceOrderStatus.Draft)]
        [TestCase(ServiceOrderStatus.Scheduled)]
        [TestCase(ServiceOrderStatus.InProgress)]
        public void Cancel_ShouldChangeStatusToCancelled(ServiceOrderStatus initialStatus)
        {
            // Arrange
            var order = CreateOrder();

            if (initialStatus == ServiceOrderStatus.Scheduled)
                order.Schedule(DateTimeOffset.UtcNow);

            if (initialStatus == ServiceOrderStatus.InProgress)
            {
                order.Schedule(DateTimeOffset.UtcNow);
                order.Start();
            }

            // Act
            order.Cancel();

            // Assert
            Assert.That(order.Status, Is.EqualTo(ServiceOrderStatus.Cancelled));
        }

        [Test]
        public void Cancel_ShouldThrow_WhenOrderIsCompleted()
        {
            // Arrange
            var order = CreateOrder();
            order.Schedule(DateTimeOffset.UtcNow);
            order.Start();
            order.Complete();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => order.Cancel());
        }

        [Test]
        public void Cancel_ShouldThrow_WhenOrderIsAlreadyCancelled()
        {
            // Arrange
            var order = CreateOrder();
            order.Cancel();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => order.Cancel());
        }

        [Test]
        public void UpdateDetails_ShouldUpdateOrderNumberAndDescription()
        {
            // Arrange
            var order = CreateOrder();

            // Act
            order.UpdateDetails(" so-002 ", " Updated service description ");

            // Assert
            Assert.That(order.OrderNumber, Is.EqualTo("SO-002"));
            Assert.That(order.Description, Is.EqualTo("Updated service description"));
        }

        [Test]
        public void UpdateDetails_ShouldAllowUpdatesWhenScheduled()
        {
            // Arrange
            var order = CreateOrder();
            order.Schedule(DateTimeOffset.UtcNow);

            // Act
            order.UpdateDetails("SO-002", "Updated description");

            // Assert
            Assert.That(order.OrderNumber, Is.EqualTo("SO-002"));
            Assert.That(order.Description, Is.EqualTo("Updated description"));
        }

        [TestCase(ServiceOrderStatus.InProgress)]
        [TestCase(ServiceOrderStatus.Completed)]
        [TestCase(ServiceOrderStatus.Cancelled)]
        public void UpdateDetails_ShouldThrow_WhenOrderCannotBeUpdated(
            ServiceOrderStatus status)
        {
            // Arrange
            var order = CreateOrder();

            switch (status)
            {
                case ServiceOrderStatus.InProgress:
                    order.Schedule(DateTimeOffset.UtcNow);
                    order.Start();
                    break;

                case ServiceOrderStatus.Completed:
                    order.Schedule(DateTimeOffset.UtcNow);
                    order.Start();
                    order.Complete();
                    break;

                case ServiceOrderStatus.Cancelled:
                    order.Cancel();
                    break;
            }

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                order.UpdateDetails("SO-002", "Updated description"));
        }
    }
}
