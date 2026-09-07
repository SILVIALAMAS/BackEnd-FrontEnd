using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.UseCases.Sectors.Queries;
using Application.UseCases.Sectors.Commands;
namespace TicketSystem2.Api.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class SectorsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public SectorsController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet("event/{eventId}")]
        public async Task<IActionResult> GetByEvent(int eventId)
        {
            var result = await _mediator.Send(new GetSectorsByEventQuery(eventId));
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateSectorCommand command)
        {
            var result = await _mediator.Send(command);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
