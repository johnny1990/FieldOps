using FieldOps.Domain.Common;

namespace FieldOps.Domain.Entities
{
    public class OperationMeasurement : BaseEntity
    {
        public Guid FieldOperationId { get; private set; }

        public string Name { get; private set; } = string.Empty;
        public decimal Value { get; private set; }
        public string Unit { get; private set; } = string.Empty;

        public string? Notes { get; private set; }

        public DateTimeOffset MeasuredAt { get; private set; }

        public bool IsActive { get; private set; } = true;

        private OperationMeasurement() { }

        public OperationMeasurement(
            Guid fieldOperationId,
            string name,
            decimal value,
            string unit,
            string? notes = null,
            DateTimeOffset? measuredAt = null)
        {
            if (fieldOperationId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Field operation ID is required.",
                    nameof(fieldOperationId));
            }

            var normalizedName = ValidateRequired(
                name, 100, nameof(name));

            var normalizedUnit = ValidateRequired(
                unit, 30, nameof(unit));

            var normalizedNotes = NormalizeOptional(
                notes, 500, nameof(notes));

            FieldOperationId = fieldOperationId;
            Name = normalizedName;
            Value = value;
            Unit = normalizedUnit;
            Notes = normalizedNotes;
            MeasuredAt = measuredAt ?? DateTimeOffset.UtcNow;
        }

        public void UpdateDetails(
            string name,
            decimal value,
            string unit,
            string? notes)
        {
            EnsureActive();

            var normalizedName = ValidateRequired(
                name, 100, nameof(name));

            var normalizedUnit = ValidateRequired(
                unit, 30, nameof(unit));

            var normalizedNotes = NormalizeOptional(
                notes, 500, nameof(notes));

            Name = normalizedName;
            Value = value;
            Unit = normalizedUnit;
            Notes = normalizedNotes;
        }

        public void Deactivate()
        {
            EnsureActive();

            IsActive = false;
        }

        private void EnsureActive()
        {
            if (!IsActive)
            {
                throw new InvalidOperationException(
                    "Inactive measurements cannot be modified.");
            }
        }

        private static string ValidateRequired(
            string value,
            int maxLength,
            string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    $"{parameterName} is required.",
                    parameterName);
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

        private static string? NormalizeOptional(
            string? value,
            int maxLength,
            string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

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
