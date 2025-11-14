using PremiumCalculator.Api.Domain.Enums;

namespace PremiumCalculator.Api.Domain.Models
{
    public sealed class RatingFactor
    {
        public OccupationRating Rating { get; init; }
        public decimal Factor { get; init; }
    }
}
