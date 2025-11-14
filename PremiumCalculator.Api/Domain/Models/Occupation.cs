using PremiumCalculator.Api.Domain.Enums;

namespace PremiumCalculator.Api.Domain.Models
{
    public sealed class Occupation
    {
        public required string Code { get; init; }
        public required string Name { get; init; }
        public required OccupationRating Rating { get; init; }
    }
}
