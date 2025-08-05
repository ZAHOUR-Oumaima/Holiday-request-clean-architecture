using HolidayManager.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HolidayManager.Infrastructure.Persistence.Entities
{
    public class HolidayRequestEntity
    {
        public Guid Id { get; set; }
        public string Collaborator { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Observation { get; set; }
        public DateTime RequestDate { get; set; }
        public ValidationStatus Status { get; set; }
    }
}
