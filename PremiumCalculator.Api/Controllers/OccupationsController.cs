using Microsoft.AspNetCore.Mvc;
using PremiumCalculator.Api.Domain.Services;
using PremiumCalculator.Api.Dtos;

namespace PremiumCalculator.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class OccupationsController : ControllerBase
    {
        private readonly IPremiumService _service;

        public OccupationsController(IPremiumService service) => _service = service;

        [HttpGet]
        public ActionResult<IEnumerable<OccupationDto>> Get()
        {
            var list = _service.GetOccupations()
                .Select(o => new OccupationDto
                {
                    Code = o.Code,
                    Name = o.Name,
                    Rating = o.Rating,
                    Factor = _service.GetFactor(o.Rating)
                })
                .OrderBy(x => x.Name)
                .ToList();

            return Ok(list);
        }
    }
}
