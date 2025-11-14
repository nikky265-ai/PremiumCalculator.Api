using System.ComponentModel.DataAnnotations;
using PremiumCalculator.Api.Validation;

namespace PremiumCalculator.Api.Dtos
{
    public sealed class CalculatePremiumRequest
    {
        [Required]
        public string Name { get; set; } = default!;

        // If provided, takes precedence over DOB for the “Age” in the formula.
        [Range(1, 120)]
        public int? AgeNextBirthday { get; set; }

        // Optional alternative; if ANB not supplied, we compute age from DOB.
        public DateOnly? DateOfBirth { get; set; }

        [Required]
        public string OccupationCode { get; set; } = default!; // matches an Occupation.Code

        [Required]
        public decimal DeathSumInsured { get; set; }
    }
}
