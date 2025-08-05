using AutoMapper;
using HolidayManager.Application.Contracts.HolidaysRequests;
using HolidayManager.Domain.Entities;
using HolidayManager.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace HolidayManager.Infrastructure.Persistence.Repositories.HolidaysRequests
{
    public class HolidayRequestRepository : IHolidayRequestRepository
    {
        protected readonly DataBaseContext _context;
        private readonly IMapper _mapper;
        public HolidayRequestRepository(DataBaseContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Get holiday requests list
        /// </summary>
        public virtual async Task<IQueryable<HolidayRequest>> GetHolidayRequestsList()
        {
            var list = _context.HolidayRequests
                .AsQueryable();
            return _mapper.Map<IQueryable<HolidayRequest>>(list);
        }

        /// <summary>
        /// Get holiday request by id
        /// </summary>
        public virtual async Task<HolidayRequest> GetHolidayRequest(Guid id)
        {
            var holidayRequest = await _context.HolidayRequests
                .FirstOrDefaultAsync(e => e.Id == id);
            return _mapper.Map<HolidayRequest>(holidayRequest);
        }

        /// <summary>
        /// delete holiday request
        /// </summary>
        /// <param name="holidayRequest"></param>
        /// <returns></returns>
        public virtual Task RemoveAsync(HolidayRequest holiday)
        {
            var holidayEntity = _mapper.Map<HolidayRequestEntity>(holiday);
            _context.HolidayRequests.Remove(holidayEntity);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Save changes
        /// </summary>
        /// <returns></returns>
        public virtual async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Add holiday request
        /// </summary>
        /// <returns></returns>
        public virtual async Task AddAsync(HolidayRequest holiday, CancellationToken cancellationToken)
        {
            var holidayEntity = _mapper.Map<HolidayRequestEntity>(holiday);
            await _context.HolidayRequests.AddAsync(holidayEntity, cancellationToken);
        }

        /// <summary>
        /// Update holiday request
        /// </summary>
        /// <returns></returns>
        public virtual Task Update(HolidayRequest holiday)
        {
            var holidayEntity = _mapper.Map<HolidayRequestEntity>(holiday);
            _context.HolidayRequests.Update(holidayEntity);
            return Task.CompletedTask;
        }
    }
}
