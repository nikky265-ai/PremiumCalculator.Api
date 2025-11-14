using PremiumCalculator.Api.Domain.Models;
using PremiumCalculator.Api.Domain.Enums;

namespace PremiumCalculator.Api.Domain.Services
{
    public interface IPremiumService
    {
        IReadOnlyList<Occupation> GetOccupations();
        decimal GetFactor(OccupationRating rating);
        int ResolveAge(int? ageNextBirthday, DateOnly? dateOfBirth, DateOnly todayUtc);
        decimal CalculateMonthlyPremium(decimal deathSumInsured, int age, decimal factor);
    }
}
