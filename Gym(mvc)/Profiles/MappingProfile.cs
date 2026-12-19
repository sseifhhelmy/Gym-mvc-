using AutoMapper;
using Gym_mvc_.Entities;
using Gym_mvc_.ViewModels.Members;
using Gym_mvc_.Views.Membership;

namespace Gym_mvc_.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMemberships();
        }

        private void MapMember()
        {
            CreateMap<Members, MemberViewModel>()
                .ForMember(dest => dest.Gender,
                    opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.PhoneNumber,
                    opt => opt.MapFrom(src => src.Phone));

            CreateMap<Members, MemberDetailsViewModel>()
                .ForMember(dest => dest.PhoneNumber,
                  opt => opt.MapFrom(src => src.Phone))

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


            CreateMap<CreateMemberViewModel, Members>()
                .ForMember(dest => dest.Phone,
                    opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src => new Address
                    {
                        BuildingNumber = src.BuildingNumber,
                        Street = src.Street,
                        City = src.City
                    }));



            CreateMap<Members, UpdateMemberViewModel>()
    .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
    .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
    .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));



            CreateMap<UpdateMemberViewModel, Members>()
    .ForMember(dest => dest.Name, opt => opt.Ignore())
    .AfterMap((src, dest) =>
    {
        dest.Address.BuildingNumber = src.BuildingNumber;
        dest.Address.City = src.City;
        dest.Address.Street = src.Street;
        dest.UpdatedAt = DateTime.Now;
    });
        }


        private void MapMemberships()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(dest => dest.MemberName,
                    opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.PlanName,
                    opt => opt.MapFrom(src => src.Plan.Name));
        }
    }
}