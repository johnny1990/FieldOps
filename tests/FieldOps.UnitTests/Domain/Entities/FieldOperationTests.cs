using FieldOps.Domain.Entities;
using FieldOps.Domain.Enums;
using NUnit.Framework;

namespace FieldOps.UnitTests.Domain.Entities
{
    public class FieldOperationTests
    {
        private readonly Guid _serviceOrderId = Guid.NewGuid();
        private readonly Guid _employeeId = Guid.NewGuid();

        private FieldOperation CreateOperation()
        {
            return new FieldOperation(
                _serviceOrderId,
                _employeeId,
                new DateTimeOffset(2027, 1, 15, 9, 0, 0, TimeSpan.Zero),
                " Initial operation notes ");
        }

        [Test]
        public void Constructor_ShouldCreateInProgressOperation()
        {
            // Act
            var operation = CreateOperation();

            // Assert
            Assert.That(operation.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(operation.ServiceOrderId, Is.EqualTo(_serviceOrderId));
            Assert.That(operation.EmployeeId, Is.EqualTo(_employeeId));
            Assert.That(operation.StartedAt,
                Is.EqualTo(new DateTimeOffset(2027, 1, 15, 9, 0, 0, TimeSpan.Zero)));
            Assert.That(operation.Notes, Is.EqualTo("Initial operation notes"));
            Assert.That(operation.CompletedAt, Is.Null);
            Assert.That(operation.CancelledAt, Is.Null);
            Assert.That(operation.Status,
                Is.EqualTo(FieldOperationStatus.InProgress));
        }

        [Test]
        public void Constructor_ShouldUseCurrentUtcTime_WhenStartedAtIsNotProvided()
        {
            // Arrange
            var beforeCreation = DateTimeOffset.UtcNow;

            // Act
            var operation = new FieldOperation(_serviceOrderId, _employeeId);

            var afterCreation = DateTimeOffset.UtcNow;

            // Assert
            Assert.That(operation.StartedAt,
                Is.InRange(beforeCreation, afterCreation));
            Assert.That(operation.StartedAt.Offset, Is.EqualTo(TimeSpan.Zero));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenServiceOrderIdIsEmpty()
        {
            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                new FieldOperation(Guid.Empty, _employeeId));

            Assert.That(exception!.ParamName, Is.EqualTo("serviceOrderId"));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenEmployeeIdIsEmpty()
        {
            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                new FieldOperation(_serviceOrderId, Guid.Empty));

            Assert.That(exception!.ParamName, Is.EqualTo("employeeId"));
        }

        [Test]
        public void Constructor_ShouldAllowMissingNotes()
        {
            // Act
            var operation = new FieldOperation(
                _serviceOrderId, _employeeId);

            // Assert
            Assert.That(operation.Notes, Is.Null);
        }

        [Test]
        public void Constructor_ShouldNormalizeEmptyNotes()
        {
            // Act
            var operation = new FieldOperation(
                _serviceOrderId, _employeeId, notes: "   ");

            // Assert
            Assert.That(operation.Notes, Is.Null);
        }

        [Test]
        public void Constructor_ShouldThrow_WhenNotesExceedMaximumLength()
        {
            // Arrange
            var notes = new string('A', 2001);

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                new FieldOperation(
                    _serviceOrderId, _employeeId, notes: notes));

            Assert.That(exception!.ParamName, Is.EqualTo("notes"));
        }

        [Test]
        public void UpdateNotes_ShouldUpdateNotes()
        {
            // Arrange
            var operation = CreateOperation();

            // Act
            operation.UpdateNotes(" Updated operation notes ");

            // Assert
            Assert.That(operation.Notes, Is.EqualTo("Updated operation notes"));
        }

        [Test]
        public void UpdateNotes_ShouldAllowClearingNotes()
        {
            // Arrange
            var operation = CreateOperation();

            // Act
            operation.UpdateNotes(null);

            // Assert
            Assert.That(operation.Notes, Is.Null);
        }

        [Test]
        public void UpdateNotes_ShouldThrow_WhenNotesExceedMaximumLength()
        {
            // Arrange
            var operation = CreateOperation();
            var notes = new string('A', 2001);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                operation.UpdateNotes(notes));

            // Original notes remain unchanged.
            Assert.That(operation.Notes, Is.EqualTo("Initial operation notes"));
        }

        [Test]
        public void Complete_ShouldSetCompletedStatusAndTimestamp()
        {
            // Arrange
            var operation = CreateOperation();
            var completedAt = new DateTimeOffset(
                2027, 1, 15, 11, 0, 0, TimeSpan.Zero);

            // Act
            operation.Complete(completedAt);

            // Assert
            Assert.That(operation.Status,
                Is.EqualTo(FieldOperationStatus.Completed));
            Assert.That(operation.CompletedAt, Is.EqualTo(completedAt));
            Assert.That(operation.CancelledAt, Is.Null);
        }

        [Test]
        public void Complete_ShouldUseCurrentUtcTime_WhenCompletionTimeIsNotProvided()
        {
            // Arrange
            var operation = new FieldOperation(
                _serviceOrderId,
                _employeeId,
                DateTimeOffset.UtcNow.AddMinutes(-1));

            var beforeCompletion = DateTimeOffset.UtcNow;

            // Act
            operation.Complete();

            var afterCompletion = DateTimeOffset.UtcNow;

            // Assert
            Assert.That(operation.CompletedAt,
                Is.InRange(beforeCompletion, afterCompletion));
            Assert.That(operation.CompletedAt!.Value.Offset,
                Is.EqualTo(TimeSpan.Zero));
        }

        [Test]
        public void Complete_ShouldThrow_WhenCompletionTimeIsEarlierThanStart()
        {
            // Arrange
            var operation = CreateOperation();
            var completedAt = operation.StartedAt.AddMinutes(-1);

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(
                () => operation.Complete(completedAt));

            Assert.That(exception!.ParamName, Is.EqualTo("completedAt"));
            Assert.That(operation.Status,
                Is.EqualTo(FieldOperationStatus.InProgress));
            Assert.That(operation.CompletedAt, Is.Null);
        }

        [Test]
        public void Complete_ShouldThrow_WhenAlreadyCompleted()
        {
            // Arrange
            var operation = CreateOperation();
            operation.Complete(operation.StartedAt.AddHours(1));

            // Act & Assert
            Assert.Throws<InvalidOperationException>(
                () => operation.Complete(operation.StartedAt.AddHours(2)));
        }

        [Test]
        public void Complete_ShouldThrow_WhenAlreadyCancelled()
        {
            // Arrange
            var operation = CreateOperation();
            operation.Cancel(operation.StartedAt.AddMinutes(30));

            // Act & Assert
            Assert.Throws<InvalidOperationException>(
                () => operation.Complete(operation.StartedAt.AddHours(1)));
        }

        [Test]
        public void Cancel_ShouldSetCancelledStatusAndTimestamp()
        {
            // Arrange
            var operation = CreateOperation();
            var cancelledAt = operation.StartedAt.AddMinutes(30);

            // Act
            operation.Cancel(cancelledAt);

            // Assert
            Assert.That(operation.Status,
                Is.EqualTo(FieldOperationStatus.Cancelled));
            Assert.That(operation.CancelledAt, Is.EqualTo(cancelledAt));
            Assert.That(operation.CompletedAt, Is.Null);
        }

        [Test]
        public void Cancel_ShouldUseCurrentUtcTime_WhenCancellationTimeIsNotProvided()
        {
            // Arrange
            var operation = new FieldOperation(
                _serviceOrderId,
                _employeeId,
                DateTimeOffset.UtcNow.AddMinutes(-1));

            var beforeCancellation = DateTimeOffset.UtcNow;

            // Act
            operation.Cancel();

            var afterCancellation = DateTimeOffset.UtcNow;

            // Assert
            Assert.That(operation.CancelledAt,
                Is.InRange(beforeCancellation, afterCancellation));
            Assert.That(operation.CancelledAt!.Value.Offset,
                Is.EqualTo(TimeSpan.Zero));
        }

        [Test]
        public void Cancel_ShouldThrow_WhenCancellationTimeIsEarlierThanStart()
        {
            // Arrange
            var operation = CreateOperation();
            var cancelledAt = operation.StartedAt.AddMinutes(-1);

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(
                () => operation.Cancel(cancelledAt));

            Assert.That(exception!.ParamName, Is.EqualTo("cancelledAt"));
            Assert.That(operation.Status,
                Is.EqualTo(FieldOperationStatus.InProgress));
            Assert.That(operation.CancelledAt, Is.Null);
        }

        [Test]
        public void Cancel_ShouldThrow_WhenAlreadyCancelled()
        {
            // Arrange
            var operation = CreateOperation();
            operation.Cancel(operation.StartedAt.AddMinutes(30));

            // Act & Assert
            Assert.Throws<InvalidOperationException>(
                () => operation.Cancel(operation.StartedAt.AddHours(1)));
        }

        [Test]
        public void UpdateNotes_ShouldThrow_WhenOperationIsCompleted()
        {
            // Arrange
            var operation = CreateOperation();
            operation.Complete(operation.StartedAt.AddHours(1));

            // Act & Assert
            Assert.Throws<InvalidOperationException>(
                () => operation.UpdateNotes("New notes"));
        }

        [Test]
        public void UpdateNotes_ShouldThrow_WhenOperationIsCancelled()
        {
            // Arrange
            var operation = CreateOperation();
            operation.Cancel(operation.StartedAt.AddMinutes(30));

            // Act & Assert
            Assert.Throws<InvalidOperationException>(
                () => operation.UpdateNotes("New notes"));
        }
    }
}
