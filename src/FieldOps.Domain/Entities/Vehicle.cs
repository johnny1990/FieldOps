using FieldOps.Domain.Common;

namespace FieldOps.Domain.Entities
{
    public class Vehicle : BaseEntity
    {
        public string RegistrationNumber { get; private set; } = string.Empty;
        public string Make { get; private set; } = string.Empty;
        public string Model { get; private set; } = string.Empty;
        public int? ManufacturingYear { get; private set; }
        public bool IsActive { get; private set; } = true;

        private Vehicle() { }

        public Vehicle(
            string registrationNumber,
            string make,
            string model,
            int? manufacturingYear = null)
        {
            SetRegistrationNumber(registrationNumber);
            UpdateDetails(make, model, manufacturingYear);
        }

        public void UpdateDetails(
            string make,
            string model,
            int? manufacturingYear)
        {
            var normalizedMake = ValidateRequired(
                make, 100, nameof(make));

            var normalizedModel = ValidateRequired(
                model, 100, nameof(model));

            if (manufacturingYear.HasValue &&
                (manufacturingYear.Value < 1886 ||
                 manufacturingYear.Value > DateTime.UtcNow.Year + 1))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(manufacturingYear),
                    "Manufacturing year is outside the supported range.");
            }

            Make = normalizedMake;
            Model = normalizedModel;
            ManufacturingYear = manufacturingYear;
        }

        public void Activate() => IsActive = true;

        public void Deactivate() => IsActive = false;

        private void SetRegistrationNumber(string registrationNumber)
        {
            RegistrationNumber = ValidateRequired(
                registrationNumber, 20, nameof(registrationNumber))
                .ToUpperInvariant();
        }

        private static string ValidateRequired(
            string value,
            int maxLength,
            string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    $"{parameterName} is required.", parameterName);
            }

            value = value.Trim();

            if (value.Length > maxLength)
            {
                throw new ArgumentException(
                    $"{parameterName} cannot exceed {maxLength} characters.",
                    parameterName);
            }

            return value;
        }
    }
}