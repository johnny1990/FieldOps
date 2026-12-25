using FieldOps.Domain.Common;

namespace FieldOps.Domain.Entities
{
    public class CustomerSignOff : BaseEntity
    {
        public Guid FieldOperationId { get; private set; }

        public string SignerName { get; private set; } = string.Empty;
        public string? SignerEmail { get; private set; }

        public string SignatureStorageReference { get; private set; } = string.Empty;

        public DateTimeOffset SignedAt { get; private set; }

        public string? Notes { get; private set; }

        public bool IsActive { get; private set; } = true;

        private CustomerSignOff() { }

        public CustomerSignOff(
            Guid fieldOperationId,
            string signerName,
            string signatureStorageReference,
            string? signerEmail = null,
            string? notes = null,
            DateTimeOffset? signedAt = null)
        {
            if (fieldOperationId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Field operation ID is required.",
                    nameof(fieldOperationId));
            }

            var normalizedSignerName = ValidateRequired(
                signerName, 150, nameof(signerName));

            var normalizedSignatureReference = ValidateRequired(
                signatureStorageReference, 500, nameof(signatureStorageReference));

            var normalizedSignerEmail = NormalizeOptional(
                signerEmail, 256, nameof(signerEmail));

            var normalizedNotes = NormalizeOptional(
                notes, 1000, nameof(notes));

            FieldOperationId = fieldOperationId;
            SignerName = normalizedSignerName;
            SignatureStorageReference = normalizedSignatureReference;
            SignerEmail = normalizedSignerEmail;
            Notes = normalizedNotes;
            SignedAt = signedAt ?? DateTimeOffset.UtcNow;
        }

        public void UpdateDetails(
            string signerName,
            string? signerEmail,
            string? notes)
        {
            EnsureActive();

            var normalizedSignerName = ValidateRequired(
                signerName, 150, nameof(signerName));

            var normalizedSignerEmail = NormalizeOptional(
                signerEmail, 256, nameof(signerEmail));

            var normalizedNotes = NormalizeOptional(
                notes, 1000, nameof(notes));

            SignerName = normalizedSignerName;
            SignerEmail = normalizedSignerEmail;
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
                    "Inactive customer sign-offs cannot be modified.");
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