using System.ComponentModel.DataAnnotations;

namespace PremiumCalculator.Api.Validation
{
    public sealed class PositiveMoneyAttribute : ValidationAttribute
    {
        public PositiveMoneyAttribute() : base("Value must be greater than 0.") { }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null) return new ValidationResult(ErrorMessage);
            if (value is decimal dec && dec > 0) return ValidationResult.Success;
            return new ValidationResult(ErrorMessage);
        }
    }
}
