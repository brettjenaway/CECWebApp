using AutoMapper;

namespace CECWebApp.API.Profiles
{
    public class AttendeeProfile : Profile
    {
        public AttendeeProfile()
        {
            CreateMap<Domain.Entities.Attendee, Models.AttendeeDto>();
        }
    }
}