using FieldOps.Domain.Common;

namespace FieldOps.Domain.Entities
{
    public class Employee : BaseEntity
    {
        public string EmployeeNumber { get; private set; } = string.Empty;
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public string? Email { get; private set; }
        public string? PhoneNumber { get; private set; }
        public bool IsActive { get; private set; } = true;

        private Employee() { }

        public Employee(
            string employeeNumber,
            string firstName,
            string lastName,
            string? email = null,
            string? phoneNumber = null)
        {
            SetEmployeeNumber(employeeNumber);
            UpdateDetails(firstName, lastName, email, phoneNumber);
        }

        public void UpdateDetails(
            string firstName,
            string lastName,
            string? email,
            string? phoneNumber)
        {
            var normalizedFirstName = ValidateRequired(
                firstName, 100, nameof(firstName));

            var normalizedLastName = ValidateRequired(
                lastName, 100, nameof(lastName));

            var normalizedEmail = NormalizeOptional(
                email, 256, nameof(email));

            var normalizedPhoneNumber = NormalizeOptional(
                phoneNumber, 30, nameof(phoneNumber));

            FirstName = normalizedFirstName;
            LastName = normalizedLastName;
            Email = normalizedEmail;
            PhoneNumber = normalizedPhoneNumber;
        }

        public void Activate() => IsActive = true;

        public void Deactivate() => IsActive = false;

        private void SetEmployeeNumber(string employeeNumber)
        {
            EmployeeNumber = ValidateRequired(
                employeeNumber, 50, nameof(employeeNumber)).ToUpperInvariant();
        }

        private static string ValidateRequired(
            string value,
            int maxLength,
            string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(
                    $"{parameterName} is required.", parameterName);

            value = value.Trim();

            if (value.Length > maxLength)
                throw new ArgumentException(
                    $"{parameterName} cannot exceed {maxLength} characters.",
                    parameterName);

            return value;
        }

        private static string? NormalizeOptional(
            string? value,
            int maxLength,
            string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            value = value.Trim();

            if (value.Length > maxLength)
                throw new ArgumentException(
                    $"{parameterName} cannot exceed {maxLength} characters.",
                    parameterName);

            return value;
        }
    }
}
