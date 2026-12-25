
using FieldOps.Domain.Common;

namespace FieldOps.Domain.Entities
{
    public class ServiceLocation : BaseEntity
    {
        public Guid CustomerId { get; private set; }

        public string Name { get; private set; } = string.Empty;

        public string AddressLine1 { get; private set; } = string.Empty;

        public string? AddressLine2 { get; private set; }

        public string City { get; private set; } = string.Empty;

        public string? Region { get; private set; }

        public string? PostalCode { get; private set; }

        public string Country { get; private set; } = string.Empty;

        public string? SiteContactName { get; private set; }

        public string? SiteContactPhone { get; private set; }

        public bool IsActive { get; private set; } = true;

        private ServiceLocation()
        {
        }

        public ServiceLocation(
            Guid customerId,
            string name,
            string addressLine1,
            string city,
            string country,
            string? addressLine2 = null,
            string? region = null,
            string? postalCode = null,
            string? siteContactName = null,
            string? siteContactPhone = null)
        {
            if (customerId == Guid.Empty)
                throw new ArgumentException(
                    "Customer ID is required.", nameof(customerId));

            CustomerId = customerId;

            UpdateDetails(
                name,
                addressLine1,
                city,
                country,
                addressLine2,
                region,
                postalCode,
                siteContactName,
                siteContactPhone);
        }

        public void UpdateDetails(
            string name,
            string addressLine1,
            string city,
            string country,
            string? addressLine2,
            string? region,
            string? postalCode,
            string? siteContactName,
            string? siteContactPhone)
        {
            Name = ValidateRequired(name, 200, nameof(name));
            AddressLine1 = ValidateRequired(
                addressLine1, 200, nameof(addressLine1));
            City = ValidateRequired(city, 100, nameof(city));
            Country = ValidateRequired(country, 100, nameof(country));

            AddressLine2 = NormalizeOptional(
                addressLine2, 200, nameof(addressLine2));

            Region = NormalizeOptional(region, 100, nameof(region));

            PostalCode = NormalizeOptional(
                postalCode, 20, nameof(postalCode));

            SiteContactName = NormalizeOptional(
                siteContactName, 150, nameof(siteContactName));

            SiteContactPhone = NormalizeOptional(
                siteContactPhone, 30, nameof(siteContactPhone));
        }

        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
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