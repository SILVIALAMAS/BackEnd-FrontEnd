using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.UseCases.Events.Queries;
using Application.UseCases.Events.Commands;

namespace TicketSystem2.Api.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public EventsController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllEventsQuery());
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetEventByIdQuery(id));
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateEventCommand command)
        {
            var result = await _mediator.Send(command);
            return result.Success?CreatedAtAction(nameof(GetById), new { id = command.Dto.Name }, result) : BadRequest(result);
        }
    }
}
