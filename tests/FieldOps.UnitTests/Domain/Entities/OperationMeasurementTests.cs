using FieldOps.Domain.Entities;
using NUnit.Framework;

namespace FieldOps.UnitTests.Domain.Entities
{
    public class OperationMeasurementTests
    {
        private readonly Guid _fieldOperationId = Guid.NewGuid();

        private OperationMeasurement CreateMeasurement()
        {
            return new OperationMeasurement(
                _fieldOperationId,
                " Weight ",
                850.50m,
                " kg ",
                " Measured at the site ",
                new DateTimeOffset(2027, 1, 15, 9, 0, 0, TimeSpan.Zero));
        }

        [Test]
        public void Constructor_ShouldCreateActiveMeasurement()
        {
            // Act
            var measurement = CreateMeasurement();

            // Assert
            Assert.That(measurement.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(measurement.FieldOperationId, Is.EqualTo(_fieldOperationId));
            Assert.That(measurement.Name, Is.EqualTo("Weight"));
            Assert.That(measurement.Value, Is.EqualTo(850.50m));
            Assert.That(measurement.Unit, Is.EqualTo("kg"));
            Assert.That(measurement.Notes, Is.EqualTo("Measured at the site"));
            Assert.That(measurement.MeasuredAt,
                Is.EqualTo(new DateTimeOffset(
                    2027, 1, 15, 9, 0, 0, TimeSpan.Zero)));
            Assert.That(measurement.IsActive, Is.True);
        }

        [Test]
        public void Constructor_ShouldThrow_WhenFieldOperationIdIsEmpty()
        {
            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                new OperationMeasurement(
                    Guid.Empty, "Weight", 100m, "kg"));

            Assert.That(exception!.ParamName, Is.EqualTo("fieldOperationId"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_ShouldThrow_WhenNameIsRequired(string? name)
        {
            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                new OperationMeasurement(
                    _fieldOperationId, name!, 100m, "kg"));

            Assert.That(exception!.ParamName, Is.EqualTo("name"));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenNameExceedsMaximumLength()
        {
            // Arrange
            var name = new string('A', 101);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new OperationMeasurement(
                    _fieldOperationId, name, 100m, "kg"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_ShouldThrow_WhenUnitIsRequired(string? unit)
        {
            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                new OperationMeasurement(
                    _fieldOperationId, "Weight", 100m, unit!));

            Assert.That(exception!.ParamName, Is.EqualTo("unit"));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenUnitExceedsMaximumLength()
        {
            // Arrange
            var unit = new string('A', 31);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new OperationMeasurement(
                    _fieldOperationId, "Weight", 100m, unit));
        }

        [Test]
        public void Constructor_ShouldAllowNegativeValues()
        {
            // Act
            var measurement = new OperationMeasurement(
                _fieldOperationId,
                "Temperature",
                -5.25m,
                "°C");

            // Assert
            Assert.That(measurement.Value, Is.EqualTo(-5.25m));
        }

        [Test]
        public void Constructor_ShouldAllowZeroValue()
        {
            // Act
            var measurement = new OperationMeasurement(
                _fieldOperationId,
                "Distance",
                0m,
                "km");

            // Assert
            Assert.That(measurement.Value, Is.Zero);
        }

        [Test]
        public void Constructor_ShouldAllowMissingNotes()
        {
            // Act
            var measurement = new OperationMeasurement(
                _fieldOperationId,
                "Quantity",
                12m,
                "items");

            // Assert
            Assert.That(measurement.Notes, Is.Null);
        }

        [Test]
        public void Constructor_ShouldNormalizeEmptyNotes()
        {
            // Act
            var measurement = new OperationMeasurement(
                _fieldOperationId,
                "Quantity",
                12m,
                "items",
                "   ");

            // Assert
            Assert.That(measurement.Notes, Is.Null);
        }

        [Test]
        public void Constructor_ShouldThrow_WhenNotesExceedMaximumLength()
        {
            // Arrange
            var notes = new string('A', 501);

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                new OperationMeasurement(
                    _fieldOperationId,
                    "Quantity",
                    12m,
                    "items",
                    notes));

            Assert.That(exception!.ParamName, Is.EqualTo("notes"));
        }

        [Test]
        public void Constructor_ShouldUseCurrentUtcTime_WhenMeasuredAtIsNotProvided()
        {
            // Arrange
            var beforeCreation = DateTimeOffset.UtcNow;

            // Act
            var measurement = new OperationMeasurement(
                _fieldOperationId,
                "Weight",
                100m,
                "kg");

            var afterCreation = DateTimeOffset.UtcNow;

            // Assert
            Assert.That(measurement.MeasuredAt,
                Is.InRange(beforeCreation, afterCreation));
            Assert.That(measurement.MeasuredAt.Offset,
                Is.EqualTo(TimeSpan.Zero));
        }

        [Test]
        public void UpdateDetails_ShouldUpdateAllMeasurementDetails()
        {
            // Arrange
            var measurement = CreateMeasurement();

            // Act
            measurement.UpdateDetails(
                " Distance ",
                24.75m,
                " km ",
                " Updated measurement ");

            // Assert
            Assert.That(measurement.Name, Is.EqualTo("Distance"));
            Assert.That(measurement.Value, Is.EqualTo(24.75m));
            Assert.That(measurement.Unit, Is.EqualTo("km"));
            Assert.That(measurement.Notes, Is.EqualTo("Updated measurement"));
        }

        [Test]
        public void UpdateDetails_ShouldAllowClearingNotes()
        {
            // Arrange
            var measurement = CreateMeasurement();

            // Act
            measurement.UpdateDetails(
                "Weight", 900m, "kg", null);

            // Assert
            Assert.That(measurement.Notes, Is.Null);
        }

        [Test]
        public void UpdateDetails_ShouldNotPartiallyUpdate_WhenNameIsInvalid()
        {
            // Arrange
            var measurement = CreateMeasurement();

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                measurement.UpdateDetails(
                    " ", 900m, "kg", "Updated notes"));

            // Assert original values remain unchanged.
            Assert.That(measurement.Name, Is.EqualTo("Weight"));
            Assert.That(measurement.Value, Is.EqualTo(850.50m));
            Assert.That(measurement.Unit, Is.EqualTo("kg"));
            Assert.That(measurement.Notes, Is.EqualTo("Measured at the site"));
        }

        [Test]
        public void UpdateDetails_ShouldNotPartiallyUpdate_WhenUnitIsInvalid()
        {
            // Arrange
            var measurement = CreateMeasurement();

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                measurement.UpdateDetails(
                    "Distance", 24.75m, " ", "Updated notes"));

            // Assert original values remain unchanged.
            Assert.That(measurement.Name, Is.EqualTo("Weight"));
            Assert.That(measurement.Value, Is.EqualTo(850.50m));
            Assert.That(measurement.Unit, Is.EqualTo("kg"));
            Assert.That(measurement.Notes, Is.EqualTo("Measured at the site"));
        }

        [Test]
        public void UpdateDetails_ShouldNotPartiallyUpdate_WhenNotesAreTooLong()
        {
            // Arrange
            var measurement = CreateMeasurement();
            var notes = new string('A', 501);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                measurement.UpdateDetails(
                    "Distance", 24.75m, "km", notes));

            // Assert original values remain unchanged.
            Assert.That(measurement.Name, Is.EqualTo("Weight"));
            Assert.That(measurement.Value, Is.EqualTo(850.50m));
            Assert.That(measurement.Unit, Is.EqualTo("kg"));
            Assert.That(measurement.Notes, Is.EqualTo("Measured at the site"));
        }

        [Test]
        public void UpdateDetails_ShouldAllowNegativeValue()
        {
            // Arrange
            var measurement = CreateMeasurement();

            // Act
            measurement.UpdateDetails(
                "Temperature", -10.5m, "°C", null);

            // Assert
            Assert.That(measurement.Value, Is.EqualTo(-10.5m));
        }

        [Test]
        public void Deactivate_ShouldSetIsActiveToFalse()
        {
            // Arrange
            var measurement = CreateMeasurement();

            // Act
            measurement.Deactivate();

            // Assert
            Assert.That(measurement.IsActive, Is.False);
        }

        [Test]
        public void Deactivate_ShouldThrow_WhenAlreadyInactive()
        {
            // Arrange
            var measurement = CreateMeasurement();
            measurement.Deactivate();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(
                () => measurement.Deactivate());
        }

        [Test]
        public void UpdateDetails_ShouldThrow_WhenMeasurementIsInactive()
        {
            // Arrange
            var measurement = CreateMeasurement();
            measurement.Deactivate();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                measurement.UpdateDetails(
                    "Distance", 24.75m, "km", null));
        }
    }
}
