using FieldOps.Domain.Entities;
using NUnit.Framework;

namespace FieldOps.UnitTests.Domain.Entities
{
    public class ServiceLocationTests
    {
        private static ServiceLocation CreateValidLocation()
        {
            return new ServiceLocation(
                Guid.NewGuid(),
                "Main Warehouse",
                "123 Industrial Road",
                "Bucharest",
                "Romania",
                "Building A",
                "Ilfov",
                "077190",
                "John Smith",
                "0712345678");
        }

        [Test]
        public void Constructor_WithValidData_ShouldCreateLocation()
        {
            // Arrange
            var customerId = Guid.NewGuid();

            // Act
            var location = new ServiceLocation(
                customerId,
                "Main Warehouse",
                "123 Industrial Road",
                "Bucharest",
                "Romania");

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(location.Id, Is.Not.EqualTo(Guid.Empty));
                Assert.That(location.CustomerId, Is.EqualTo(customerId));
                Assert.That(location.Name, Is.EqualTo("Main Warehouse"));
                Assert.That(location.AddressLine1,
                    Is.EqualTo("123 Industrial Road"));
                Assert.That(location.City, Is.EqualTo("Bucharest"));
                Assert.That(location.Country, Is.EqualTo("Romania"));
                Assert.That(location.IsActive, Is.True);
            });
        }

        [Test]
        public void Constructor_WithEmptyCustomerId_ShouldThrow()
        {
            Assert.Throws<ArgumentException>(() =>
                new ServiceLocation(
                    Guid.Empty,
                    "Main Warehouse",
                    "123 Industrial Road",
                    "Bucharest",
                    "Romania"));
        }

        [Test]
        public void Constructor_ShouldTrimRequiredFields()
        {
            var location = new ServiceLocation(
                Guid.NewGuid(),
                " Main Warehouse ",
                " 123 Industrial Road ",
                " Bucharest ",
                " Romania ");

            Assert.Multiple(() =>
            {
                Assert.That(location.Name, Is.EqualTo("Main Warehouse"));
                Assert.That(location.AddressLine1,
                    Is.EqualTo("123 Industrial Road"));
                Assert.That(location.City, Is.EqualTo("Bucharest"));
                Assert.That(location.Country, Is.EqualTo("Romania"));
            });
        }

        [Test]
        public void Constructor_WithEmptyOptionalFields_ShouldSetNull()
        {
            var location = new ServiceLocation(
                Guid.NewGuid(),
                "Main Warehouse",
                "123 Industrial Road",
                "Bucharest",
                "Romania",
                " ",
                null,
                " ",
                "",
                " ");

            Assert.Multiple(() =>
            {
                Assert.That(location.AddressLine2, Is.Null);
                Assert.That(location.Region, Is.Null);
                Assert.That(location.PostalCode, Is.Null);
                Assert.That(location.SiteContactName, Is.Null);
                Assert.That(location.SiteContactPhone, Is.Null);
            });
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_WithInvalidName_ShouldThrow(string? name)
        {
            Assert.Throws<ArgumentException>(() =>
                new ServiceLocation(
                    Guid.NewGuid(),
                    name!,
                    "123 Industrial Road",
                    "Bucharest",
                    "Romania"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_WithInvalidAddress_ShouldThrow(
            string? address)
        {
            Assert.Throws<ArgumentException>(() =>
                new ServiceLocation(
                    Guid.NewGuid(),
                    "Main Warehouse",
                    address!,
                    "Bucharest",
                    "Romania"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_WithInvalidCity_ShouldThrow(string? city)
        {
            Assert.Throws<ArgumentException>(() =>
                new ServiceLocation(
                    Guid.NewGuid(),
                    "Main Warehouse",
                    "123 Industrial Road",
                    city!,
                    "Romania"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_WithInvalidCountry_ShouldThrow(
            string? country)
        {
            Assert.Throws<ArgumentException>(() =>
                new ServiceLocation(
                    Guid.NewGuid(),
                    "Main Warehouse",
                    "123 Industrial Road",
                    "Bucharest",
                    country!));
        }

        [Test]
        public void Constructor_WithNameExceeding200Characters_ShouldThrow()
        {
            var name = new string('A', 201);

            Assert.Throws<ArgumentException>(() =>
                new ServiceLocation(
                    Guid.NewGuid(),
                    name,
                    "123 Industrial Road",
                    "Bucharest",
                    "Romania"));
        }

        [Test]
        public void Constructor_WithPostalCodeExceeding20Characters_ShouldThrow()
        {
            var postalCode = new string('1', 21);

            Assert.Throws<ArgumentException>(() =>
                new ServiceLocation(
                    Guid.NewGuid(),
                    "Main Warehouse",
                    "123 Industrial Road",
                    "Bucharest",
                    "Romania",
                    postalCode: postalCode));
        }

        [Test]
        public void UpdateDetails_WithValidData_ShouldUpdateLocation()
        {
            // Arrange
            var location = CreateValidLocation();

            // Act
            location.UpdateDetails(
                "Secondary Warehouse",
                "456 Logistics Street",
                "Cluj-Napoca",
                "Romania",
                "Building B",
                "Cluj",
                "400001",
                "Jane Doe",
                "0723456789");

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(location.Name, Is.EqualTo("Secondary Warehouse"));
                Assert.That(location.AddressLine1,
                    Is.EqualTo("456 Logistics Street"));
                Assert.That(location.City, Is.EqualTo("Cluj-Napoca"));
                Assert.That(location.Country, Is.EqualTo("Romania"));
                Assert.That(location.Region, Is.EqualTo("Cluj"));
                Assert.That(location.PostalCode, Is.EqualTo("400001"));
                Assert.That(location.SiteContactName, Is.EqualTo("Jane Doe"));
                Assert.That(location.SiteContactPhone, Is.EqualTo("0723456789"));
            });
        }

        [Test]
        public void UpdateDetails_ShouldNotChangeCustomerId()
        {
            // Arrange
            var location = CreateValidLocation();
            var originalCustomerId = location.CustomerId;

            // Act
            location.UpdateDetails(
                "Updated Warehouse",
                "456 Logistics Street",
                "Cluj-Napoca",
                "Romania",
                null,
                null,
                null,
                null,
                null);

            // Assert
            Assert.That(location.CustomerId, Is.EqualTo(originalCustomerId));
        }

        [Test]
        public void Deactivate_ShouldSetIsActiveToFalse()
        {
            var location = CreateValidLocation();

            location.Deactivate();

            Assert.That(location.IsActive, Is.False);
        }

        [Test]
        public void Activate_ShouldSetIsActiveToTrue()
        {
            var location = CreateValidLocation();
            location.Deactivate();

            location.Activate();

            Assert.That(location.IsActive, Is.True);
        }
    }
}
