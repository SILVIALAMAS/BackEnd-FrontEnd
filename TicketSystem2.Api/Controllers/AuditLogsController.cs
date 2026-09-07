using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.UseCases.AuditLogs.Queries;

namespace TicketSystem2.Api.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AuditLogsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AuditLogsController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAuditLogsQuery());
            return Ok(result);
        }
    }
}