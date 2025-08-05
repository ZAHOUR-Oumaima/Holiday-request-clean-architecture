using HolidayManager.Domain.Enums;

namespace HolidayManager.Domain.Entities
{
    public class HolidayRequest
    {
        public Guid Id { get; set; }
        public string Collaborator { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Observation { get; set; }
        public DateTime RequestDate { get; set; }
        public ValidationStatus Status { get; set; }

        /// <summary>
        /// Returns true if the holiday request is currently awaiting validation.
        /// </summary>
        public bool IsPending() => Status == ValidationStatus.AwaitingValidation;

        /// <summary>
        /// Returns true if the holiday request has already been validated.
        /// </summary>
        public bool IsValidated() => Status == ValidationStatus.Valid;

        /// <summary>
        /// Calculates the total duration of the holiday request in days, including both start and end dates.
        /// </summary>
        public int GetDurationInDays() => (EndDate - StartDate).Days + 1;

        /// <summary>
        /// Marks the holiday request as validated.
        /// </summary>
        public void Validate()
        {
            Status = ValidationStatus.Valid;
        }
    }
}
