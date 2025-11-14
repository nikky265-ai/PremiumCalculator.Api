using PremiumCalculator.Api.Domain.Enums;

namespace PremiumCalculator.Api.Dtos
{
    public sealed class OccupationDto
    {
        public required string Code { get; init; }
        public required string Name { get; init; }
        public required OccupationRating Rating { get; init; }
        public required decimal Factor { get; init; }
    }
}
