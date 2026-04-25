using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("flights")]
public class FlightsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetFlights()
    {
        var flights = new[]
        {
            new { Id = 1, Origin = "LIM", Destination = "CUZ", Price = 120 },
            new { Id = 2, Origin = "LIM", Destination = "ARE", Price = 150 }
        };

        return Ok(flights);
    }

    [HttpGet("{id}")]
    public IActionResult GetFlight(int id)
    {
        var flight = new { Id = id, Origin = "LIM", Destination = "CUZ", Price = 120 };
        return Ok(flight);
    }
}