using FieldOps.Domain.Common;
using FieldOps.Domain.Enums;

namespace FieldOps.Domain.Entities
{
    public class OperationEvidence : BaseEntity
    {
        public Guid FieldOperationId { get; private set; }

        public EvidenceType EvidenceType { get; private set; }

        public string FileName { get; private set; } = string.Empty;
        public string ContentType { get; private set; } = string.Empty;
        public long FileSizeBytes { get; private set; }
        public string StorageReference { get; private set; } = string.Empty;

        public string? Description { get; private set; }

        public DateTimeOffset CapturedAt { get; private set; }

        public bool IsActive { get; private set; } = true;

        private OperationEvidence() { }

        public OperationEvidence(
            Guid fieldOperationId,
            EvidenceType evidenceType,
            string fileName,
            string contentType,
            long fileSizeBytes,
            string storageReference,
            string? description = null,
            DateTimeOffset? capturedAt = null)
        {
            if (fieldOperationId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Field operation ID is required.",
                    nameof(fieldOperationId));
            }

            if (!Enum.IsDefined(evidenceType))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(evidenceType),
                    "Evidence type is invalid.");
            }

            var normalizedFileName = ValidateRequired(
                fileName, 255, nameof(fileName));

            var normalizedContentType = ValidateRequired(
                contentType, 150, nameof(contentType));

            if (fileSizeBytes <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(fileSizeBytes),
                    "File size must be greater than zero.");
            }

            var normalizedStorageReference = ValidateRequired(
                storageReference, 500, nameof(storageReference));

            var normalizedDescription = NormalizeOptional(
                description, 500, nameof(description));

            FieldOperationId = fieldOperationId;
            EvidenceType = evidenceType;
            FileName = normalizedFileName;
            ContentType = normalizedContentType;
            FileSizeBytes = fileSizeBytes;
            StorageReference = normalizedStorageReference;
            Description = normalizedDescription;
            CapturedAt = capturedAt ?? DateTimeOffset.UtcNow;
        }

        public void UpdateDescription(string? description)
        {
            if (!IsActive)
            {
                throw new InvalidOperationException(
                    "Inactive evidence cannot be modified.");
            }

            Description = NormalizeOptional(
                description, 500, nameof(description));
        }

        public void Deactivate()
        {
            if (!IsActive)
            {
                throw new InvalidOperationException(
                    "Evidence is already inactive.");
            }

            IsActive = false;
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
