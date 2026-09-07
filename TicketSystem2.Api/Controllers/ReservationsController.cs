using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.UseCases.Reservations.Queries;
using Application.UseCases.Reservations.Commands;
namespace TicketSystem2.Api.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ReservationsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ReservationsController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetBy(int userId)
        {
            var result = await _mediator.Send(new GetUserReservationsQuery(userId));
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> Reserve(ReserveSeatCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.Success)
            
                return result.Code switch
                { 404 => NotFound(result), 409 => Conflict(result), _ => BadRequest(result) };
            
            return Ok(result);
        }
        [HttpPut("{reservationId}/confirm")]
        public async Task<IActionResult> Confirm(Guid reservationId, [FromQuery]int userId)
        {
            
            var result = await _mediator.Send(new ConfirmReservationCommand(reservationId, userId));
            if (!result.Success)
            {
                return result.Code switch
                { 404 => NotFound(result), 403 => Forbid(), _ => BadRequest(result) };
            }
            return Ok(result);
        }
    }

}
