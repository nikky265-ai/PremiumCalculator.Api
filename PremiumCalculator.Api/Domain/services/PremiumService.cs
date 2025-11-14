using PremiumCalculator.Api.Domain.Enums;
using PremiumCalculator.Api.Domain.Models;

namespace PremiumCalculator.Api.Domain.Services
{
    public sealed class PremiumService : IPremiumService
    {
        // In-memory seeds (could be EF Core later)
        private static readonly IReadOnlyList<Occupation> _occupations = new List<Occupation>
        {
            new() { Code = "CLEANER",  Name = "Cleaner",  Rating = OccupationRating.LightManual },
            new() { Code = "DOCTOR",   Name = "Doctor",   Rating = OccupationRating.Professional },
            new() { Code = "AUTHOR",   Name = "Author",   Rating = OccupationRating.WhiteCollar },
            new() { Code = "FARMER",   Name = "Farmer",   Rating = OccupationRating.HeavyManual },
            new() { Code = "MECHANIC", Name = "Mechanic", Rating = OccupationRating.HeavyManual },
            new() { Code = "FLORIST",  Name = "Florist",  Rating = OccupationRating.LightManual },
            new() { Code = "OTHER",    Name = "Other",    Rating = OccupationRating.HeavyManual },
        };

        private static readonly IReadOnlyDictionary<OccupationRating, decimal> _ratingFactors =
            new Dictionary<OccupationRating, decimal>
            {
                [OccupationRating.Professional] = 1.50m,
                [OccupationRating.WhiteCollar] = 2.25m,
                [OccupationRating.LightManual] = 11.50m,
                [OccupationRating.HeavyManual] = 31.75m
            };

        public IReadOnlyList<Occupation> GetOccupations() => _occupations;

        public decimal GetFactor(OccupationRating rating) => _ratingFactors[rating];

        public int ResolveAge(int? ageNextBirthday, DateOnly? dateOfBirth, DateOnly todayUtc)
        {
            if (ageNextBirthday.HasValue)
                return ageNextBirthday.Value;

            if (!dateOfBirth.HasValue)
                throw new ArgumentException("Either AgeNextBirthday or DateOfBirth must be provided.");

            // Compute Age Next Birthday from DOB & today
            var dob = dateOfBirth.Value;
            var age = todayUtc.Year - dob.Year;
            if (new DateOnly(todayUtc.Year, dob.Month, dob.Day) <= todayUtc)
            {
                // birthday already occurred this year → ANB = age + 1
                return age + 1;
            }
            else
            {
                // birthday not yet this year → current age is age-1 technically, ANB still age+1
                return age;
            }
        }

        public decimal CalculateMonthlyPremium(decimal deathSumInsured, int age, decimal factor)
        {
            // (DeathCover * Factor * Age) / 1000 * 12
            var annual = (deathSumInsured * factor * age) / 1000m;
            var monthly = annual * 12m;
            return Math.Round(monthly, 2, MidpointRounding.AwayFromZero);
        }
    }
}
