using GymSystem.Repositores.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Members;

namespace GymSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemeberRepository _memeberRepository;
        public MemberService(IMemeberRepository memeberRepository)
        {
            _memeberRepository = memeberRepository;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
           var members = await _memeberRepository.GetAllAsyns(ct);
            var memberViewModels = members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });
            return memberViewModels;
        }
    }
}
