using HolidayManager.Domain.Enums;
using MediatR;

namespace HolidayManager.Application.HolidaysRequests.Commands.CreateHolidayRequest
{
    public record CreateHolidayRequestCommand(string Collaborator, DateTime StartDate, DateTime EndDate, string Observation, DateTime RequestDate) : IRequest<Guid>;
}
