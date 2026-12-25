using FieldOps.Domain.Entities;
using NUnit.Framework;

namespace FieldOps.UnitTests.Domain.Entities
{
    public class EmployeeTests
    {
        private static Employee CreateEmployee()
        {
            return new Employee(
                " emp-001 ",
                " John ",
                " Smith ",
                " john.smith@example.com ",
                " 0712345678 ");
        }

        [Test]
        public void Constructor_ShouldCreateActiveEmployee()
        {
            // Act
            var employee = CreateEmployee();

            // Assert
            Assert.That(employee.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(employee.EmployeeNumber, Is.EqualTo("EMP-001"));
            Assert.That(employee.FirstName, Is.EqualTo("John"));
            Assert.That(employee.LastName, Is.EqualTo("Smith"));
            Assert.That(employee.Email, Is.EqualTo("john.smith@example.com"));
            Assert.That(employee.PhoneNumber, Is.EqualTo("0712345678"));
            Assert.That(employee.IsActive, Is.True);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_ShouldThrow_WhenEmployeeNumberIsRequired(
            string? employeeNumber)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new Employee(employeeNumber!, "John", "Smith"));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenEmployeeNumberExceedsMaximumLength()
        {
            // Arrange
            var employeeNumber = new string('A', 51);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new Employee(employeeNumber, "John", "Smith"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_ShouldThrow_WhenFirstNameIsRequired(
            string? firstName)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new Employee("EMP-001", firstName!, "Smith"));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenFirstNameExceedsMaximumLength()
        {
            // Arrange
            var firstName = new string('A', 101);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new Employee("EMP-001", firstName, "Smith"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_ShouldThrow_WhenLastNameIsRequired(
            string? lastName)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new Employee("EMP-001", "John", lastName!));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenLastNameExceedsMaximumLength()
        {
            // Arrange
            var lastName = new string('A', 101);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new Employee("EMP-001", "John", lastName));
        }

        [Test]
        public void Constructor_ShouldAllowMissingOptionalContactDetails()
        {
            // Act
            var employee = new Employee("EMP-001", "John", "Smith");

            // Assert
            Assert.That(employee.Email, Is.Null);
            Assert.That(employee.PhoneNumber, Is.Null);
        }

        [Test]
        public void Constructor_ShouldNormalizeEmptyOptionalContactDetails()
        {
            // Act
            var employee = new Employee(
                "EMP-001", "John", "Smith", "  ", "  ");

            // Assert
            Assert.That(employee.Email, Is.Null);
            Assert.That(employee.PhoneNumber, Is.Null);
        }

        [Test]
        public void Constructor_ShouldThrow_WhenEmailExceedsMaximumLength()
        {
            // Arrange
            var email = new string('a', 257);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new Employee("EMP-001", "John", "Smith", email));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenPhoneNumberExceedsMaximumLength()
        {
            // Arrange
            var phoneNumber = new string('1', 31);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new Employee(
                    "EMP-001", "John", "Smith", null, phoneNumber));
        }

        [Test]
        public void UpdateDetails_ShouldUpdateEmployeeDetails()
        {
            // Arrange
            var employee = CreateEmployee();

            // Act
            employee.UpdateDetails(
                " Robert ",
                " Brown ",
                " robert.brown@example.com ",
                " 0798765432 ");

            // Assert
            Assert.That(employee.FirstName, Is.EqualTo("Robert"));
            Assert.That(employee.LastName, Is.EqualTo("Brown"));
            Assert.That(employee.Email, Is.EqualTo("robert.brown@example.com"));
            Assert.That(employee.PhoneNumber, Is.EqualTo("0798765432"));
        }

        [Test]
        public void UpdateDetails_ShouldAllowClearingOptionalContactDetails()
        {
            // Arrange
            var employee = CreateEmployee();

            // Act
            employee.UpdateDetails("John", "Smith", null, null);

            // Assert
            Assert.That(employee.Email, Is.Null);
            Assert.That(employee.PhoneNumber, Is.Null);
        }

        [Test]
        public void UpdateDetails_ShouldNotPartiallyUpdate_WhenInputIsInvalid()
        {
            // Arrange
            var employee = CreateEmployee();

            // Act
            Assert.Throws<ArgumentException>(() =>
                employee.UpdateDetails(
                    "Robert",
                    " ",
                    "robert@example.com",
                    "0798765432"));

            // Assert
            Assert.That(employee.FirstName, Is.EqualTo("John"));
            Assert.That(employee.LastName, Is.EqualTo("Smith"));
            Assert.That(employee.Email, Is.EqualTo("john.smith@example.com"));
            Assert.That(employee.PhoneNumber, Is.EqualTo("0712345678"));
        }

        [Test]
        public void Deactivate_ShouldSetIsActiveToFalse()
        {
            // Arrange
            var employee = CreateEmployee();

            // Act
            employee.Deactivate();

            // Assert
            Assert.That(employee.IsActive, Is.False);
        }

        [Test]
        public void Activate_ShouldSetIsActiveToTrue()
        {
            // Arrange
            var employee = CreateEmployee();
            employee.Deactivate();

            // Act
            employee.Activate();

            // Assert
            Assert.That(employee.IsActive, Is.True);
        }

        [Test]
        public void EmployeeNumber_ShouldRemainUnchanged_WhenUpdatingDetails()
        {
            // Arrange
            var employee = CreateEmployee();

            // Act
            employee.UpdateDetails(
                "Robert", "Brown", null, null);

            // Assert
            Assert.That(employee.EmployeeNumber, Is.EqualTo("EMP-001"));
        }
    }
}
