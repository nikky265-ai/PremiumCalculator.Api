using Microsoft.AspNetCore.Mvc;
using PremiumCalculator.Api.Domain.Services;
using PremiumCalculator.Api.Dtos;

namespace PremiumCalculator.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class PremiumController : ControllerBase
    {
        private readonly IPremiumService _service;

        public PremiumController(IPremiumService service) => _service = service;

        [HttpPost("calculate")]
        public ActionResult<CalculatePremiumResponse> Calculate([FromBody] CalculatePremiumRequest request)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var occupations = _service.GetOccupations();
            var occ = occupations.FirstOrDefault(o =>
                string.Equals(o.Code, request.OccupationCode, StringComparison.OrdinalIgnoreCase));

            if (occ is null)
                return BadRequest(new { error = $"Unknown OccupationCode '{request.OccupationCode}'." });

            var factor = _service.GetFactor(occ.Rating);
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            int age;

            try
            {
                age = _service.ResolveAge(request.AgeNextBirthday, request.DateOfBirth, today);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }

            var monthly = _service.CalculateMonthlyPremium(request.DeathSumInsured, age, factor);

            var response = new CalculatePremiumResponse
            {
                MonthlyPremium = monthly,
                AgeUsed = age,
                Occupation = occ.Name,
                RatingFactor = factor,
                Formula = "(DeathCover * Factor * Age) / 1000 * 12"
            };

            return Ok(response);
        }
    }
}
