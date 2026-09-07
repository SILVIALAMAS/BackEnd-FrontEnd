using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.UseCases.Seats.Queries;

namespace TicketSystem2.Api.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class SeatsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public SeatsController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet("available/{sectorId}")]
        public async Task<IActionResult> GetAvailable(int sectorId)
        {
            var result = await _mediator.Send(new GetAvailableSeatsQuery(sectorId));
            return Ok(result);
        }
    }
}
