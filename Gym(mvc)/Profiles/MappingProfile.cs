using AutoMapper;
using Gym_mvc_.Entities;
using Gym_mvc_.ViewModels.Members;
using Gym_mvc_.ViewModels.Membership;
using Gym_mvc_.Views.Membership;
using Gym_mvc_.ViewModels.Sessions;
using Gym_mvc_.ViewModels.Trainers;

namespace Gym_mvc_.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMemberships();
            MapSessions();
            MapTrainers();
        }

        private void MapTrainers()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()))
                .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.ToString("d MMM yyyy")))
                .ForMember(d => d.Address, o => o.MapFrom(s => $"{s.Address.BuildingNumber} - {s.Address.Street} - {s.Address.City}"))
                .ForMember(d => d.Specialties, o => o.MapFrom(s => s.Specialties.ToString()));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(d => d.HireDate, o => o.Ignore())
                .ForMember(d => d.Address, o => o.MapFrom(s => new Address
                {
                    BuildingNumber = s.BuildingNumber,
                    Street = s.Street,
                    City = s.City
                }));

            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));

            CreateMap<TrainerToUpdateViewModel, Trainer>()
                .ForMember(d => d.Name, o => o.Ignore())
                .AfterMap((s, d) =>
                {
                    d.Address.BuildingNumber = s.BuildingNumber;
                    d.Address.Street = s.Street;
                    d.Address.City = s.City;
                });
        }

        private void MapSessions()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(d => d.TrainerName, o => o.MapFrom(s => s.Trainer.Name));
            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Session, UpdateSessionViewModel>();
            CreateMap<UpdateSessionViewModel, Session>();
            CreateMap<Trainer, TrainerSelectListViewModel>();
        }

        private void MapMember()
        {
            CreateMap<Members, MemberViewModel>()
                .ForMember(dest => dest.Gender,
                    opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.PhoneNumber,
                    opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.HasPhoto,
                    opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.Photo)));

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
                .ForMember(dest => dest.Photo, opt => opt.Ignore())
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
    .ForMember(dest => dest.PhotoFile, opt => opt.Ignore())
    .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
    .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
    .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));



            CreateMap<UpdateMemberViewModel, Members>()
    .ForMember(dest => dest.Name, opt => opt.Ignore())
    .ForMember(dest => dest.Photo, opt => opt.Ignore())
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

            CreateMap<Members, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }
    }
}
