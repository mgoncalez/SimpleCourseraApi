using System.ComponentModel.DataAnnotations;

namespace SimpleCourseraApi.Validation
{
    public class AgeRangeAttribute : ValidationAttribute
    {
        private readonly int _minAge;
        private readonly int _maxAge;

        public AgeRangeAttribute(int minAge = 1, int maxAge = 119)
        {
            _minAge = minAge;
            _maxAge = maxAge;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is int age)
            {
                if (age < _minAge || age > _maxAge)
                {
                    return new ValidationResult($"Age must be between {_minAge} and {_maxAge}");
                }
            }
            return ValidationResult.Success;
        }
    }

    public class UniqueEmailAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is string email && !string.IsNullOrEmpty(email))
            {
                // This validation will be handled in the service layer for uniqueness
                // Here we just validate the email format
                if (!new EmailAddressAttribute().IsValid(email))
                {
                    return new ValidationResult("Invalid email format");
                }
            }
            return ValidationResult.Success;
        }
    }
}