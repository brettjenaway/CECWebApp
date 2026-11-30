using AutoMapper;

namespace CECWebApp.API.Profiles
{
    public class EventProfile : Profile
    {
        public EventProfile()
        {
            CreateMap<Domain.Entities.Event, Models.EventDto>();
        }
    }
}
