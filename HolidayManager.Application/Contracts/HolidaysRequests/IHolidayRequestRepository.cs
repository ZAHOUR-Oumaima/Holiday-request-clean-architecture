using HolidayManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HolidayManager.Application.Contracts.HolidaysRequests
{
    public interface IHolidayRequestRepository
    {
        /// <summary>
        /// Get holiday requests list
        /// </summary>
        Task<IQueryable<HolidayRequest>> GetHolidayRequestsList();

        /// <summary>
        /// Get holiday request by id
        /// </summary>
        Task<HolidayRequest> GetHolidayRequest(Guid id);

        /// <summary>
        /// delete holiday request
        /// </summary>
        Task RemoveAsync(HolidayRequest holidayRequest);

        /// <summary>
        /// Save changes
        /// </summary>
        Task SaveChangesAsync();

        /// <summary>
        /// Add holiday request
        /// </summary>
        Task AddAsync(HolidayRequest holiday, CancellationToken cancellationToken);

        /// <summary>
        /// Update holiday request
        /// </summary>
        Task Update(HolidayRequest holiday);
    }
}
