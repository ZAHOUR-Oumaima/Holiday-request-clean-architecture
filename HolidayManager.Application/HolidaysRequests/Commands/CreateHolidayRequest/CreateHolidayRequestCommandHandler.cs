using HolidayManager.Application.Contracts.HolidaysRequests;
using HolidayManager.Domain.Entities;
using HolidayManager.Domain.Enums;
using MediatR;

namespace HolidayManager.Application.HolidaysRequests.Commands.CreateHolidayRequest
{
    public class CreateHolidayRequestCommandHandler : IRequestHandler<CreateHolidayRequestCommand, Guid>
    {
        private readonly IHolidayRequestRepository _holidayRepository;

        public CreateHolidayRequestCommandHandler(IHolidayRequestRepository holidayRepository)
        {
            _holidayRepository = holidayRepository;
        }

        public async Task<Guid> Handle(CreateHolidayRequestCommand request, CancellationToken cancellationToken)
        {
            var holiday = new HolidayRequest
            {
                Id = Guid.NewGuid(),
                Collaborator = request.Collaborator,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Observation = request.Observation,
                RequestDate = request.RequestDate,
                Status = ValidationStatus.AwaitingValidation,
            };

            await _holidayRepository.AddAsync(holiday, cancellationToken);

            return holiday.Id;
        }
    }
}
