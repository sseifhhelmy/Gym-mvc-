using AutoMapper;
using Gym_mvc_.Entities;
using Gym_mvc_.ViewModels.Members;

namespace Gym_mvc_.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
        }

        private void MapMember()
        {
            CreateMap<Members, MemberViewModel>()
                .ForMember(dest => dest.Gender,
                    opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.PhoneNumber,
                    opt => opt.MapFrom(src => src.Phone));

            CreateMap<Members, MemberDetailsViewModel>()

                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src =>
                        $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))

                .ForMember(d => d.PlanName,
                    o => o.MapFrom(s => s.Memberships
                        .Select(mp => mp.Plan.Name)
                        .FirstOrDefault()))

                .ForMember(d => d.MemberShipStartDate,
                    o => o.MapFrom(s => s.Memberships.Any()
                        ? s.Memberships.First().StartDate.ToShortDateString()
                        : null))

                .ForMember(d => d.MemberShipEndDate,
                    o => o.MapFrom(s => s.Memberships.Any()
                        ? s.Memberships.First().EndDate.ToShortDateString()
                        : null))

                .ForMember(d => d.MemberShipStatus,
                    o => o.Ignore());
        }
    }
}