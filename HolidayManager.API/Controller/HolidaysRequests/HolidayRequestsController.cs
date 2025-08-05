using HolidayManager.Application.HolidaysRequests.Commands.CreateHolidayRequest;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HolidayManager.API.Controller.HolidaysRequests
{
    [Route("api/[controller]")]
    [ApiController]
    public class HolidayRequestsController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpPost]
        public async Task<Guid> Create(CreateHolidayRequestCommand cmd)
        {
            var id = await _mediator.Send(cmd);
            return id;
        }
    }
}
