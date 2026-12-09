using AutoMapper;
using GymSystem.Entites;
using GymSystem.ViewModels;
using GymSystem.ViewModels.Members;

namespace GymSystem.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMemberShip();

        }
        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
    .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()));
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()))
                .ForMember(D => D.Address, opt => opt.MapFrom(S => $"{S.Address.BuildingNumber} {S.Address.Street} {S.Address.City}"))
                .ForMember(D => D.DateOfBirth, opt => opt.MapFrom(S => S.DateOfBirth.ToString()))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.First().Plan.Name : null))
                .ForMember(D => D.MemberShipStatus, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.First().Status : null))
                .ForMember(D => D.MemberShipStartDate, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.First().StartDate.ToString() : null))
                .ForMember(D => D.MemberShipEndDate, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.First().EndDate.ToString() : null))
            ;
            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.City))
                .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street))
                ;
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D => D.Address, opt => opt.MapFrom(S => new Address()
                {
                    BuildingNumber = S.BuildingNumber,
                    Street = S.Street,
                    City = S.City
                }));
            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.UpdateAt = DateTime.Now;
                });
        }
        private void MapMemberShip()
        {
            CreateMap<MemberShip, MemberShipViewModel>()
                .ForMember(D=>D.MemberName,opt=>opt.MapFrom(S=>S.Member.Name))
                .ForMember(D=>D.PlanName,opt=>opt.MapFrom(S=>S.Plan.Name))
            ;
        }
    }
}
