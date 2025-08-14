using Microsoft.AspNetCore.Mvc;

namespace AstroApi.Controllers;

[ApiController]
[Route("astrology")]
public class AstrologyController : ControllerBase
{
    public record AstrologyRequest(
        DateTime birthDate,
        string birthTime,   // "HH:mm"
        string birthPlace
    );

    [HttpPost]
    public IActionResult Post([FromBody] AstrologyRequest req)
    {
        if (!TimeSpan.TryParse(req.birthTime, out _))
            return BadRequest(new { error = "birthTime must be HH:mm (24h)" });

        // Placeholder response (we'll wire the real library after deploy)
        var result = new {
            sun = "Leo 21°",
            moon = "Capricorn 3°",
            ascendant = "Scorpio 7°",
            note = "Placeholder response until we wire the library."
        };

        return Ok(result);
    }
}
