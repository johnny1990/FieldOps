using FieldOps.Domain.Common;

namespace FieldOps.Domain.Entities
{
    public class Customer : BaseEntity
    {
        public string Name { get; private set; } = string.Empty;

        public string Code { get; private set; } = string.Empty;

        public string? Email { get; private set; }

        public string? PhoneNumber { get; private set; }

        public bool IsActive { get; private set; } = true;

        private Customer()
        {
        }

        public Customer(
            string name,
            string code,
            string? email = null,
            string? phoneNumber = null)
        {
            SetName(name);
            SetCode(code);
            SetContactDetails(email, phoneNumber);
        }

        public void UpdateDetails(
            string name,
            string code,
            string? email,
            string? phoneNumber)
        {
            SetName(name);
            SetCode(code);
            SetContactDetails(email, phoneNumber);
        }

        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        private void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "Customer name is required.", nameof(name));

            name = name.Trim();

            if (name.Length > 200)
                throw new ArgumentException(
                    "Customer name cannot exceed 200 characters.", nameof(name));

            Name = name;
        }

        private void SetCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException(
                    "Customer code is required.", nameof(code));

            code = code.Trim();

            if (code.Length > 50)
                throw new ArgumentException(
                    "Customer code cannot exceed 50 characters.", nameof(code));

            Code = code.ToUpperInvariant();
        }

        private void SetContactDetails(string? email, string? phoneNumber)
        {
            email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
            phoneNumber = string.IsNullOrWhiteSpace(phoneNumber)
                ? null
                : phoneNumber.Trim();

            if (email?.Length > 256)
                throw new ArgumentException(
                    "Email cannot exceed 256 characters.", nameof(email));

            if (phoneNumber?.Length > 30)
                throw new ArgumentException(
                    "Phone number cannot exceed 30 characters.", nameof(phoneNumber));

            Email = email;
            PhoneNumber = phoneNumber;
        }
    }
}