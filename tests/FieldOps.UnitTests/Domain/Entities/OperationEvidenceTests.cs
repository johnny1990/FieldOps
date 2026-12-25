using FieldOps.Domain.Entities;
using FieldOps.Domain.Enums;
using NUnit.Framework;

namespace FieldOps.UnitTests.Domain.Entities
{
    public class OperationEvidenceTests
    {
        private readonly Guid _fieldOperationId = Guid.NewGuid();

        private static OperationEvidence CreateEvidence(
            Guid fieldOperationId)
        {
            return new OperationEvidence(
                fieldOperationId,
                EvidenceType.Photo,
                " site-photo.jpg ",
                " image/jpeg ",
                1024,
                "field-operations/123/site-photo.jpg",
                " Site condition before work ",
                new DateTimeOffset(2027, 1, 15, 9, 0, 0, TimeSpan.Zero));
        }

        [Test]
        public void Constructor_ShouldCreateActiveEvidence()
        {
            // Act
            var evidence = CreateEvidence(_fieldOperationId);

            // Assert
            Assert.That(evidence.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(evidence.FieldOperationId, Is.EqualTo(_fieldOperationId));
            Assert.That(evidence.EvidenceType, Is.EqualTo(EvidenceType.Photo));
            Assert.That(evidence.FileName, Is.EqualTo("site-photo.jpg"));
            Assert.That(evidence.ContentType, Is.EqualTo("image/jpeg"));
            Assert.That(evidence.FileSizeBytes, Is.EqualTo(1024));
            Assert.That(evidence.StorageReference,
                Is.EqualTo("field-operations/123/site-photo.jpg"));
            Assert.That(evidence.Description,
                Is.EqualTo("Site condition before work"));
            Assert.That(evidence.CapturedAt,
                Is.EqualTo(new DateTimeOffset(
                    2027, 1, 15, 9, 0, 0, TimeSpan.Zero)));
            Assert.That(evidence.IsActive, Is.True);
        }

        [Test]
        public void Constructor_ShouldThrow_WhenFieldOperationIdIsEmpty()
        {
            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                new OperationEvidence(
                    Guid.Empty,
                    EvidenceType.Photo,
                    "photo.jpg",
                    "image/jpeg",
                    1024,
                    "operations/photo.jpg"));

            Assert.That(exception!.ParamName, Is.EqualTo("fieldOperationId"));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenEvidenceTypeIsInvalid()
        {
            // Act & Assert
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
                new OperationEvidence(
                    _fieldOperationId,
                    (EvidenceType)999,
                    "photo.jpg",
                    "image/jpeg",
                    1024,
                    "operations/photo.jpg"));

            Assert.That(exception!.ParamName, Is.EqualTo("evidenceType"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_ShouldThrow_WhenFileNameIsRequired(
            string? fileName)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new OperationEvidence(
                    _fieldOperationId,
                    EvidenceType.Photo,
                    fileName!,
                    "image/jpeg",
                    1024,
                    "operations/photo.jpg"));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenFileNameExceedsMaximumLength()
        {
            // Arrange
            var fileName = new string('A', 252) + ".jpg";

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new OperationEvidence(
                    _fieldOperationId,
                    EvidenceType.Photo,
                    fileName,
                    "image/jpeg",
                    1024,
                    "operations/photo.jpg"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_ShouldThrow_WhenContentTypeIsRequired(
            string? contentType)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new OperationEvidence(
                    _fieldOperationId,
                    EvidenceType.Photo,
                    "photo.jpg",
                    contentType!,
                    1024,
                    "operations/photo.jpg"));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenContentTypeExceedsMaximumLength()
        {
            // Arrange
            var contentType = new string('A', 151);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new OperationEvidence(
                    _fieldOperationId,
                    EvidenceType.Photo,
                    "photo.jpg",
                    contentType,
                    1024,
                    "operations/photo.jpg"));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Constructor_ShouldThrow_WhenFileSizeIsNotPositive(
            long fileSizeBytes)
        {
            // Act & Assert
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
                new OperationEvidence(
                    _fieldOperationId,
                    EvidenceType.Photo,
                    "photo.jpg",
                    "image/jpeg",
                    fileSizeBytes,
                    "operations/photo.jpg"));

            Assert.That(exception!.ParamName, Is.EqualTo("fileSizeBytes"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_ShouldThrow_WhenStorageReferenceIsRequired(
            string? storageReference)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new OperationEvidence(
                    _fieldOperationId,
                    EvidenceType.Photo,
                    "photo.jpg",
                    "image/jpeg",
                    1024,
                    storageReference!));
        }

        [Test]
        public void Constructor_ShouldThrow_WhenStorageReferenceExceedsMaximumLength()
        {
            // Arrange
            var storageReference = new string('A', 501);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new OperationEvidence(
                    _fieldOperationId,
                    EvidenceType.Photo,
                    "photo.jpg",
                    "image/jpeg",
                    1024,
                    storageReference));
        }

        [Test]
        public void Constructor_ShouldAllowMissingDescription()
        {
            // Act
            var evidence = new OperationEvidence(
                _fieldOperationId,
                EvidenceType.Document,
                "report.pdf",
                "application/pdf",
                2048,
                "operations/report.pdf");

            // Assert
            Assert.That(evidence.Description, Is.Null);
        }

        [Test]
        public void Constructor_ShouldNormalizeEmptyDescription()
        {
            // Act
            var evidence = new OperationEvidence(
                _fieldOperationId,
                EvidenceType.Other,
                "file.bin",
                "application/octet-stream",
                1024,
                "operations/file.bin",
                "   ");

            // Assert
            Assert.That(evidence.Description, Is.Null);
        }

        [Test]
        public void Constructor_ShouldThrow_WhenDescriptionExceedsMaximumLength()
        {
            // Arrange
            var description = new string('A', 501);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new OperationEvidence(
                    _fieldOperationId,
                    EvidenceType.Photo,
                    "photo.jpg",
                    "image/jpeg",
                    1024,
                    "operations/photo.jpg",
                    description));
        }

        [Test]
        public void Constructor_ShouldUseCurrentUtcTime_WhenCapturedAtIsNotProvided()
        {
            // Arrange
            var beforeCreation = DateTimeOffset.UtcNow;

            // Act
            var evidence = new OperationEvidence(
                _fieldOperationId,
                EvidenceType.Photo,
                "photo.jpg",
                "image/jpeg",
                1024,
                "operations/photo.jpg");

            var afterCreation = DateTimeOffset.UtcNow;

            // Assert
            Assert.That(evidence.CapturedAt,
                Is.InRange(beforeCreation, afterCreation));
            Assert.That(evidence.CapturedAt.Offset,
                Is.EqualTo(TimeSpan.Zero));
        }

        [TestCase(EvidenceType.Photo)]
        [TestCase(EvidenceType.Document)]
        [TestCase(EvidenceType.Other)]
        public void Constructor_ShouldAcceptAllSupportedEvidenceTypes(
            EvidenceType evidenceType)
        {
            // Act
            var evidence = new OperationEvidence(
                _fieldOperationId,
                evidenceType,
                "file.dat",
                "application/octet-stream",
                1024,
                "operations/file.dat");

            // Assert
            Assert.That(evidence.EvidenceType, Is.EqualTo(evidenceType));
        }

        [Test]
        public void UpdateDescription_ShouldUpdateDescription()
        {
            // Arrange
            var evidence = CreateEvidence(_fieldOperationId);

            // Act
            evidence.UpdateDescription(" Updated description ");

            // Assert
            Assert.That(evidence.Description, Is.EqualTo("Updated description"));
        }

        [Test]
        public void UpdateDescription_ShouldAllowClearingDescription()
        {
            // Arrange
            var evidence = CreateEvidence(_fieldOperationId);

            // Act
            evidence.UpdateDescription(null);

            // Assert
            Assert.That(evidence.Description, Is.Null);
        }

        [Test]
        public void UpdateDescription_ShouldThrow_WhenDescriptionExceedsMaximumLength()
        {
            // Arrange
            var evidence = CreateEvidence(_fieldOperationId);
            var description = new string('A', 501);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                evidence.UpdateDescription(description));

            Assert.That(evidence.Description,
                Is.EqualTo("Site condition before work"));
        }

        [Test]
        public void Deactivate_ShouldSetIsActiveToFalse()
        {
            // Arrange
            var evidence = CreateEvidence(_fieldOperationId);

            // Act
            evidence.Deactivate();

            // Assert
            Assert.That(evidence.IsActive, Is.False);
        }

        [Test]
        public void Deactivate_ShouldThrow_WhenAlreadyInactive()
        {
            // Arrange
            var evidence = CreateEvidence(_fieldOperationId);
            evidence.Deactivate();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(
                () => evidence.Deactivate());
        }

        [Test]
        public void UpdateDescription_ShouldThrow_WhenEvidenceIsInactive()
        {
            // Arrange
            var evidence = CreateEvidence(_fieldOperationId);
            evidence.Deactivate();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(
                () => evidence.UpdateDescription("New description"));
        }
    }
}
