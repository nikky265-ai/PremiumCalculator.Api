namespace PremiumCalculator.Api.Dtos
{
    public sealed class CalculatePremiumResponse
    {
        public required decimal MonthlyPremium { get; init; }
        public required int AgeUsed { get; init; }
        public required string Occupation { get; init; }
        public required decimal RatingFactor { get; init; }
        public required string Formula { get; init; }
    }
}
