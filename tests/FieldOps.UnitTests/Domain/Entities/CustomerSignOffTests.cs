using FieldOps.Domain.Entities;
using NUnit.Framework;

namespace FieldOps.UnitTests.Domain.Entities
{
    public class CustomerSignOffTests
    {
        private readonly Guid _fieldOperationId = Guid.NewGuid();

        [Test]
        public void Constructor_WithValidData_CreatesCustomerSignOff()
        {
            var signOff = new CustomerSignOff(
                _fieldOperationId,
                "John Smith",
                "signatures/operation-123/signature.png",
                "john@example.com",
                "Work completed successfully.");

            Assert.Multiple(() =>
            {
                Assert.That(signOff.Id, Is.Not.EqualTo(Guid.Empty));
                Assert.That(signOff.FieldOperationId, Is.EqualTo(_fieldOperationId));
                Assert.That(signOff.SignerName, Is.EqualTo("John Smith"));
                Assert.That(signOff.SignerEmail, Is.EqualTo("john@example.com"));
                Assert.That(
                    signOff.SignatureStorageReference,
                    Is.EqualTo("signatures/operation-123/signature.png"));
                Assert.That(signOff.Notes, Is.EqualTo("Work completed successfully."));
                Assert.That(signOff.IsActive, Is.True);
            });
        }

        [Test]
        public void Constructor_WithEmptyFieldOperationId_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                new CustomerSignOff(
                    Guid.Empty,
                    "John Smith",
                    "signatures/signature.png"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_WithInvalidSignerName_ThrowsArgumentException(
            string? signerName)
        {
            Assert.Throws<ArgumentException>(() =>
                new CustomerSignOff(
                    _fieldOperationId,
                    signerName!,
                    "signatures/signature.png"));
        }

        [Test]
        public void Constructor_WithSignerNameExceedingMaximumLength_ThrowsArgumentException()
        {
            var signerName = new string('A', 151);

            Assert.Throws<ArgumentException>(() =>
                new CustomerSignOff(
                    _fieldOperationId,
                    signerName,
                    "signatures/signature.png"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_WithInvalidSignatureReference_ThrowsArgumentException(
            string? reference)
        {
            Assert.Throws<ArgumentException>(() =>
                new CustomerSignOff(
                    _fieldOperationId,
                    "John Smith",
                    reference!));
        }

        [Test]
        public void Constructor_WithSignatureReferenceExceedingMaximumLength_ThrowsArgumentException()
        {
            var reference = new string('A', 501);

            Assert.Throws<ArgumentException>(() =>
                new CustomerSignOff(
                    _fieldOperationId,
                    "John Smith",
                    reference));
        }

        [Test]
        public void Constructor_WithOptionalFieldsMissing_CreatesCustomerSignOff()
        {
            var signOff = new CustomerSignOff(
                _fieldOperationId,
                "John Smith",
                "signatures/signature.png");

            Assert.Multiple(() =>
            {
                Assert.That(signOff.SignerEmail, Is.Null);
                Assert.That(signOff.Notes, Is.Null);
            });
        }

        [Test]
        public void Constructor_WithWhitespaceOptionalFields_NormalizesThemToNull()
        {
            var signOff = new CustomerSignOff(
                _fieldOperationId,
                "John Smith",
                "signatures/signature.png",
                "   ",
                "   ");

            Assert.Multiple(() =>
            {
                Assert.That(signOff.SignerEmail, Is.Null);
                Assert.That(signOff.Notes, Is.Null);
            });
        }

        [Test]
        public void Constructor_WithOptionalFields_TrimsValues()
        {
            var signOff = new CustomerSignOff(
                _fieldOperationId,
                " John Smith ",
                " signatures/signature.png ",
                " john@example.com ",
                " Completed ");

            Assert.Multiple(() =>
            {
                Assert.That(signOff.SignerName, Is.EqualTo("John Smith"));
                Assert.That(
                    signOff.SignatureStorageReference,
                    Is.EqualTo("signatures/signature.png"));
                Assert.That(signOff.SignerEmail, Is.EqualTo("john@example.com"));
                Assert.That(signOff.Notes, Is.EqualTo("Completed"));
            });
        }

        [Test]
        public void Constructor_WithSignerEmailExceedingMaximumLength_ThrowsArgumentException()
        {
            var email = new string('a', 257);

            Assert.Throws<ArgumentException>(() =>
                new CustomerSignOff(
                    _fieldOperationId,
                    "John Smith",
                    "signatures/signature.png",
                    email));
        }

        [Test]
        public void Constructor_WithNotesExceedingMaximumLength_ThrowsArgumentException()
        {
            var notes = new string('A', 1001);

            Assert.Throws<ArgumentException>(() =>
                new CustomerSignOff(
                    _fieldOperationId,
                    "John Smith",
                    "signatures/signature.png",
                    notes: notes));
        }

        [Test]
        public void Constructor_WithoutSignedAt_UsesUtcTimestamp()
        {
            var before = DateTimeOffset.UtcNow;

            var signOff = new CustomerSignOff(
                _fieldOperationId,
                "John Smith",
                "signatures/signature.png");

            var after = DateTimeOffset.UtcNow;

            Assert.That(signOff.SignedAt, Is.InRange(before, after));
        }

        [Test]
        public void Constructor_WithSignedAt_UsesProvidedTimestamp()
        {
            var signedAt = new DateTimeOffset(
                2026, 12, 25, 10, 30, 0, TimeSpan.Zero);

            var signOff = new CustomerSignOff(
                _fieldOperationId,
                "John Smith",
                "signatures/signature.png",
                signedAt: signedAt);

            Assert.That(signOff.SignedAt, Is.EqualTo(signedAt));
        }

        [Test]
        public void UpdateDetails_WithValidData_UpdatesProperties()
        {
            var signOff = CreateCustomerSignOff();

            signOff.UpdateDetails(
                "Jane Smith",
                "jane@example.com",
                "Updated confirmation.");

            Assert.Multiple(() =>
            {
                Assert.That(signOff.SignerName, Is.EqualTo("Jane Smith"));
                Assert.That(signOff.SignerEmail, Is.EqualTo("jane@example.com"));
                Assert.That(signOff.Notes, Is.EqualTo("Updated confirmation."));
            });
        }

        [Test]
        public void UpdateDetails_WithNullOptionalFields_ClearsExistingValues()
        {
            var signOff = CreateCustomerSignOff();

            signOff.UpdateDetails("Jane Smith", null, null);

            Assert.Multiple(() =>
            {
                Assert.That(signOff.SignerEmail, Is.Null);
                Assert.That(signOff.Notes, Is.Null);
            });
        }

        [Test]
        public void UpdateDetails_WithInvalidSignerName_DoesNotModifyExistingValues()
        {
            var signOff = CreateCustomerSignOff();

            Assert.Throws<ArgumentException>(() =>
                signOff.UpdateDetails(
                    " ",
                    "new@example.com",
                    "New notes"));

            Assert.Multiple(() =>
            {
                Assert.That(signOff.SignerName, Is.EqualTo("John Smith"));
                Assert.That(signOff.SignerEmail, Is.EqualTo("john@example.com"));
                Assert.That(signOff.Notes, Is.EqualTo("Original notes."));
            });
        }

        [Test]
        public void Deactivate_SetsIsActiveToFalse()
        {
            var signOff = CreateCustomerSignOff();

            signOff.Deactivate();

            Assert.That(signOff.IsActive, Is.False);
        }

        [Test]
        public void Deactivate_WhenAlreadyInactive_ThrowsInvalidOperationException()
        {
            var signOff = CreateCustomerSignOff();

            signOff.Deactivate();

            Assert.Throws<InvalidOperationException>(() =>
                signOff.Deactivate());
        }

        [Test]
        public void UpdateDetails_WhenInactive_ThrowsInvalidOperationException()
        {
            var signOff = CreateCustomerSignOff();

            signOff.Deactivate();

            Assert.Throws<InvalidOperationException>(() =>
                signOff.UpdateDetails(
                    "Jane Smith",
                    "jane@example.com",
                    "Updated notes."));
        }

        private CustomerSignOff CreateCustomerSignOff()
        {
            return new CustomerSignOff(
                _fieldOperationId,
                "John Smith",
                "signatures/signature.png",
                "john@example.com",
                "Original notes.");
        }
    }
}
