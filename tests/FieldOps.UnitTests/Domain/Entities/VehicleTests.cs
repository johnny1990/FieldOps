using FieldOps.Domain.Entities;
using NUnit.Framework;
using NUnit.Framework.Internal;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace FieldOps.UnitTests.Domain.Entities
{
    public class VehicleTests
    {
        private static Vehicle CreateVehicle()
        {
            return new Vehicle(
                " b-123-abc ",
                " Ford ",
                " Transit ",
                2022);
        }

        [Test]
        public void Constructor_ShouldCreateActiveVehicle()
        {
            // Act
            var vehicle = CreateVehicle();

            // Assert
            Assert.That(vehicle.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(vehicle.RegistrationNumber, Is.EqualTo("B-123-ABC"));
            Assert.That(vehicle.Make, Is.EqualTo("Ford"));
            Assert.That(vehicle.Model, Is.EqualTo("Transit"));
            Assert.That(vehicle.ManufacturingYear, Is.EqualTo(2022));
            Assert.That(vehicle.IsActive, Is.True);
        }

        [Test]
        public void Constructor_ShouldAllowMissingManufacturingYear()
        {
            // Act
            var vehicle = new Vehicle("B-123-ABC", "Ford", "Transit");

            // Assert
            Assert.That(vehicle.ManufacturingYear, Is.Null);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_ShouldThrow_WhenRegistrationNumberIsRequired(
            string? registrationNumber)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new Vehicle(registrationNumber!, "Ford", "Transit"));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenRegistrationNumberExceedsMaximumLength()
        {
            // Arrange
            var registrationNumber = new string('A', 21);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new Vehicle(registrationNumber, "Ford", "Transit"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_ShouldThrow_WhenMakeIsRequired(string? make)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new Vehicle("B-123-ABC", make!, "Transit"));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenMakeExceedsMaximumLength()
        {
            // Arrange
            var make = new string('A', 101);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new Vehicle("B-123-ABC", make, "Transit"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_ShouldThrow_WhenModelIsRequired(string? model)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new Vehicle("B-123-ABC", "Ford", model!));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenModelExceedsMaximumLength()
        {
            // Arrange
            var model = new string('A', 101);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new Vehicle("B-123-ABC", "Ford", model));
        }

        [TestCase(1885)]
        [TestCase(3000)]
        public void Constructor_ShouldThrow_WhenManufacturingYearIsOutsideSupportedRange(
            int manufacturingYear)
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new Vehicle(
                    "B-123-ABC",
                    "Ford",
                    "Transit",
                    manufacturingYear));
        }

        [Test]
        public void UpdateDetails_ShouldUpdateVehicleDetails()
        {
            // Arrange
            var vehicle = CreateVehicle();

            // Act
            vehicle.UpdateDetails("Mercedes-Benz", "Sprinter", 2024);

            // Assert
            Assert.That(vehicle.Make, Is.EqualTo("Mercedes-Benz"));
            Assert.That(vehicle.Model, Is.EqualTo("Sprinter"));
            Assert.That(vehicle.ManufacturingYear, Is.EqualTo(2024));
        }

        [Test]
        public void UpdateDetails_ShouldAllowClearingManufacturingYear()
        {
            // Arrange
            var vehicle = CreateVehicle();

            // Act
            vehicle.UpdateDetails("Ford", "Transit", null);

            // Assert
            Assert.That(vehicle.ManufacturingYear, Is.Null);
        }

        [Test]
        public void UpdateDetails_ShouldNotPartiallyUpdate_WhenMakeIsInvalid()
        {
            // Arrange
            var vehicle = CreateVehicle();

            // Act
            Assert.Throws<ArgumentException>(() =>
                vehicle.UpdateDetails(" ", "Sprinter", 2024));

            // Assert
            Assert.That(vehicle.Make, Is.EqualTo("Ford"));
            Assert.That(vehicle.Model, Is.EqualTo("Transit"));
            Assert.That(vehicle.ManufacturingYear, Is.EqualTo(2022));
        }

        [Test]
        public void UpdateDetails_ShouldNotPartiallyUpdate_WhenManufacturingYearIsInvalid()
        {
            // Arrange
            var vehicle = CreateVehicle();

            // Act
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                vehicle.UpdateDetails("Mercedes-Benz", "Sprinter", 1800));

            // Assert
            Assert.That(vehicle.Make, Is.EqualTo("Ford"));
            Assert.That(vehicle.Model, Is.EqualTo("Transit"));
            Assert.That(vehicle.ManufacturingYear, Is.EqualTo(2022));
        }

        [Test]
        public void RegistrationNumber_ShouldRemainUnchanged_WhenUpdatingDetails()
        {
            // Arrange
            var vehicle = CreateVehicle();

            // Act
            vehicle.UpdateDetails("Mercedes-Benz", "Sprinter", 2024);

            // Assert
            Assert.That(vehicle.RegistrationNumber, Is.EqualTo("B-123-ABC"));
        }

        [Test]
        public void Deactivate_ShouldSetIsActiveToFalse()
        {
            // Arrange
            var vehicle = CreateVehicle();

            // Act
            vehicle.Deactivate();

            // Assert
            Assert.That(vehicle.IsActive, Is.False);
        }

        [Test]
        public void Activate_ShouldSetIsActiveToTrue()
        {
            // Arrange
            var vehicle = CreateVehicle();
            vehicle.Deactivate();

            // Act
            vehicle.Activate();

            // Assert
            Assert.That(vehicle.IsActive, Is.True);
        }
    }
}
