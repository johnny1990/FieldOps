using FieldOps.Domain.Entities;
using NUnit.Framework;

namespace FieldOps.UnitTests.Domain.Entities
{
    public class CustomerTests
    {
        [Test]
        public void Constructor_WithValidData_ShouldCreateCustomer()
        {
            // Arrange & Act
            var customer = new Customer(
                "ABC Logistics",
                "cust001",
                "contact@abc.com",
                "0712345678");

            // Assert
            NUnit.Framework.Assert.Multiple(() =>
            {
                NUnit.Framework.Assert.That(customer.Id, Is.Not.EqualTo(Guid.Empty));
                NUnit.Framework.Assert.That(customer.Name, Is.EqualTo("ABC Logistics"));
                NUnit.Framework.Assert.That(customer.Code, Is.EqualTo("CUST001"));
                NUnit.Framework.Assert.That(customer.Email, Is.EqualTo("contact@abc.com"));
                NUnit.Framework.Assert.That(customer.PhoneNumber, Is.EqualTo("0712345678"));
                NUnit.Framework.Assert.That(customer.IsActive, Is.True);
            });
        }

        [Test]
        public void Constructor_ShouldTrimNameAndCode()
        {
            // Arrange & Act
            var customer = new Customer(
                "  ABC Logistics  ",
                "  cust001  ");

            // Assert
            NUnit.Framework.Assert.That(customer.Name, Is.EqualTo("ABC Logistics"));
            NUnit.Framework.Assert.That(customer.Code, Is.EqualTo("CUST001"));
        }

        [Test]
        public void Constructor_WithEmptyOptionalContactDetails_ShouldSetNull()
        {
            // Arrange & Act
            var customer = new Customer(
                "ABC Logistics",
                "CUST001",
                " ",
                null);

            // Assert
            NUnit.Framework.Assert.That(customer.Email, Is.Null);
            NUnit.Framework.Assert.That(customer.PhoneNumber, Is.Null);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_WithInvalidName_ShouldThrowArgumentException(
            string? name)
        {
            // Act & Assert
            NUnit.Framework.Assert.Throws<ArgumentException>(() =>
                new Customer(name!, "CUST001"));
        }

        [Test]
        public void Constructor_WithNameExceeding200Characters_ShouldThrow()
        {
            // Arrange
            var name = new string('A', 201);

            // Act & Assert
            NUnit.Framework.Assert.Throws<ArgumentException>(() =>
                new Customer(name, "CUST001"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_WithInvalidCode_ShouldThrowArgumentException(
            string? code)
        {
            // Act & Assert
            NUnit.Framework.Assert.Throws<ArgumentException>(() =>
                new Customer("ABC Logistics", code!));
        }

        [Test]
        public void Constructor_WithCodeExceeding50Characters_ShouldThrow()
        {
            // Arrange
            var code = new string('A', 51);

            // Act & Assert
            NUnit.Framework.Assert.Throws<ArgumentException>(() =>
                new Customer("ABC Logistics", code));
        }

        [Test]
        public void Constructor_WithEmailExceeding256Characters_ShouldThrow()
        {
            // Arrange
            var email = new string('a', 245) + "@example.com";

            // Act & Assert
            NUnit.Framework.Assert.Throws<ArgumentException>(() =>
                new Customer("ABC Logistics", "CUST001", email));
        }

        [Test]
        public void Constructor_WithPhoneNumberExceeding30Characters_ShouldThrow()
        {
            // Arrange
            var phoneNumber = new string('1', 31);

            // Act & Assert
            NUnit.Framework.Assert.Throws<ArgumentException>(() =>
                new Customer(
                    "ABC Logistics",
                    "CUST001",
                    phoneNumber: phoneNumber));
        }

        [Test]
        public void UpdateDetails_WithValidData_ShouldUpdateCustomer()
        {
            // Arrange
            var customer = new Customer("ABC Logistics", "CUST001");

            // Act
            customer.UpdateDetails(
                "XYZ Transport",
                "xyz001",
                "info@xyz.com",
                "0723456789");

            // Assert
            NUnit.Framework.Assert.Multiple(() =>
            {
                NUnit.Framework.Assert.That(customer.Name, Is.EqualTo("XYZ Transport"));
                NUnit.Framework.Assert.That(customer.Code, Is.EqualTo("XYZ001"));
                NUnit.Framework.Assert.That(customer.Email, Is.EqualTo("info@xyz.com"));
                NUnit.Framework.Assert.That(customer.PhoneNumber, Is.EqualTo("0723456789"));
            });
        }

        [Test]
        public void Deactivate_ShouldSetIsActiveToFalse()
        {
            // Arrange
            var customer = new Customer("ABC Logistics", "CUST001");

            // Act
            customer.Deactivate();

            // Assert
            NUnit.Framework.Assert.That(customer.IsActive, Is.False);
        }

        [Test]
        public void Activate_ShouldSetIsActiveToTrue()
        {
            // Arrange
            var customer = new Customer("ABC Logistics", "CUST001");
            customer.Deactivate();

            // Act
            customer.Activate();

            // Assert
            NUnit.Framework.Assert.That(customer.IsActive, Is.True);
        }
    }
}
