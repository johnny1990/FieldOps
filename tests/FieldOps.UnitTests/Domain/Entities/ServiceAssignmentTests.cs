using FieldOps.Domain.Entities;
using FieldOps.Domain.Enums;
using NUnit.Framework;

namespace FieldOps.UnitTests.Domain.Entities
{
    public class ServiceAssignmentTests
    {
        private readonly Guid _serviceOrderId = Guid.NewGuid();
        private readonly Guid _employeeId = Guid.NewGuid();
        private readonly Guid _vehicleId = Guid.NewGuid();

        [Test]
        public void Constructor_ShouldCreateAssignedRecord()
        {
            // Arrange
            var assignedAt = new DateTimeOffset(
                2027, 1, 15, 9, 0, 0, TimeSpan.Zero);

            // Act
            var assignment = new ServiceAssignment(
                _serviceOrderId,
                _employeeId,
                _vehicleId,
                assignedAt);

            // Assert
            Assert.That(assignment.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(assignment.ServiceOrderId, Is.EqualTo(_serviceOrderId));
            Assert.That(assignment.EmployeeId, Is.EqualTo(_employeeId));
            Assert.That(assignment.VehicleId, Is.EqualTo(_vehicleId));
            Assert.That(assignment.AssignedAt, Is.EqualTo(assignedAt));
            Assert.That(assignment.CancelledAt, Is.Null);
            Assert.That(
                assignment.Status,
                Is.EqualTo(ServiceAssignmentStatus.Assigned));
        }

        [Test]
        public void Constructor_ShouldAllowAssignmentWithoutVehicle()
        {
            // Arrange
            var assignedAt = new DateTimeOffset(
                2027, 1, 15, 9, 0, 0, TimeSpan.Zero);

            // Act
            var assignment = new ServiceAssignment(
                _serviceOrderId,
                _employeeId,
                assignedAt: assignedAt);

            // Assert
            Assert.That(assignment.VehicleId, Is.Null);
            Assert.That(assignment.Status,
                Is.EqualTo(ServiceAssignmentStatus.Assigned));
        }

        [Test]
        public void Constructor_ShouldUseCurrentUtcTime_WhenAssignedAtIsNotProvided()
        {
            // Arrange
            var beforeCreation = DateTimeOffset.UtcNow;

            // Act
            var assignment = new ServiceAssignment(
                _serviceOrderId,
                _employeeId);

            var afterCreation = DateTimeOffset.UtcNow;

            // Assert
            Assert.That(
                assignment.AssignedAt,
                Is.InRange(beforeCreation, afterCreation));

            Assert.That(
                assignment.AssignedAt.Offset,
                Is.EqualTo(TimeSpan.Zero));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenServiceOrderIdIsEmpty()
        {
            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                new ServiceAssignment(Guid.Empty, _employeeId));

            Assert.That(exception!.ParamName, Is.EqualTo("serviceOrderId"));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenEmployeeIdIsEmpty()
        {
            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                new ServiceAssignment(_serviceOrderId, Guid.Empty));

            Assert.That(exception!.ParamName, Is.EqualTo("employeeId"));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenVehicleIdIsEmpty()
        {
            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                new ServiceAssignment(
                    _serviceOrderId,
                    _employeeId,
                    Guid.Empty));

            Assert.That(exception!.ParamName, Is.EqualTo("vehicleId"));
        }

        [Test]
        public void Cancel_ShouldSetCancelledStatusAndTimestamp()
        {
            // Arrange
            var assignedAt = new DateTimeOffset(
                2027, 1, 15, 9, 0, 0, TimeSpan.Zero);

            var cancelledAt = new DateTimeOffset(
                2027, 1, 15, 10, 0, 0, TimeSpan.Zero);

            var assignment = new ServiceAssignment(
                _serviceOrderId,
                _employeeId,
                _vehicleId,
                assignedAt);

            // Act
            assignment.Cancel(cancelledAt);

            // Assert
            Assert.That(
                assignment.Status,
                Is.EqualTo(ServiceAssignmentStatus.Cancelled));

            Assert.That(assignment.CancelledAt, Is.EqualTo(cancelledAt));
        }

        [Test]
        public void Cancel_ShouldUseCurrentUtcTime_WhenCancellationTimeIsNotProvided()
        {
            // Arrange
            var assignment = new ServiceAssignment(
                _serviceOrderId,
                _employeeId,
                assignedAt: DateTimeOffset.UtcNow.AddMinutes(-1));

            var beforeCancellation = DateTimeOffset.UtcNow;

            // Act
            assignment.Cancel();

            var afterCancellation = DateTimeOffset.UtcNow;

            // Assert
            Assert.That(
                assignment.CancelledAt,
                Is.InRange(beforeCancellation, afterCancellation));

            Assert.That(
                assignment.CancelledAt!.Value.Offset,
                Is.EqualTo(TimeSpan.Zero));
        }

        [Test]
        public void Cancel_ShouldThrow_WhenAssignmentIsAlreadyCancelled()
        {
            // Arrange
            var assignedAt = DateTimeOffset.UtcNow.AddMinutes(-2);

            var assignment = new ServiceAssignment(
                _serviceOrderId,
                _employeeId,
                assignedAt: assignedAt);

            assignment.Cancel(assignedAt.AddMinutes(1));

            // Act & Assert
            Assert.Throws<InvalidOperationException>(
                () => assignment.Cancel(assignedAt.AddMinutes(2)));
        }

        [Test]
        public void Cancel_ShouldThrow_WhenCancellationTimeIsEarlierThanAssignment()
        {
            // Arrange
            var assignedAt = new DateTimeOffset(
                2027, 1, 15, 10, 0, 0, TimeSpan.Zero);

            var cancelledAt = assignedAt.AddMinutes(-1);

            var assignment = new ServiceAssignment(
                _serviceOrderId,
                _employeeId,
                assignedAt: assignedAt);

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(
                () => assignment.Cancel(cancelledAt));

            Assert.That(exception!.ParamName, Is.EqualTo("cancelledAt"));

            // The assignment must remain unchanged.
            Assert.That(
                assignment.Status,
                Is.EqualTo(ServiceAssignmentStatus.Assigned));

            Assert.That(assignment.CancelledAt, Is.Null);
        }
    }
}
