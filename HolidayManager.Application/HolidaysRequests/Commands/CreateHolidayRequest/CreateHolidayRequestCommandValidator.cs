using FluentValidation;

namespace HolidayManager.Application.HolidaysRequests.Commands.CreateHolidayRequest
{
    public class CreateHolidayRequestCommandValidator : AbstractValidator<CreateHolidayRequestCommand>
    {
        public CreateHolidayRequestCommandValidator()
        {
            RuleFor(x => x.Collaborator).NotNull();
            RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate);
        }
    }
}
