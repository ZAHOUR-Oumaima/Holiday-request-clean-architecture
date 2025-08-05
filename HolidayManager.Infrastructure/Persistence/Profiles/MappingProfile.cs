using AutoMapper;
using HolidayManager.Domain.Entities;
using HolidayManager.Infrastructure.Persistence.Entities;

namespace HolidayManager.Infrastructure.Persistence.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region Holiday requests
            CreateMap<HolidayRequest, HolidayRequestEntity>()
                .ReverseMap();
            #endregion
        }
    }
}
