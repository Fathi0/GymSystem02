using AutoMapper;
using GymSystem.Repositores.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels;

namespace GymSystem.Services.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;

        public MemberShipService(
            IMemberShipRepository memberShipRepository,
            IMapper mapper
            )
        {
            this._memberShipRepository = memberShipRepository;
            this._mapper = mapper;
        }
        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default)
        {
          var MemberShips = await   _memberShipRepository.GetAllMemberShipWithMemberAndPlanAsync(ct: ct);
          var memberShipViewModels =  _mapper.Map<IEnumerable<MemberShipViewModel>>(MemberShips);
            return memberShipViewModels;
        }
    }
}
