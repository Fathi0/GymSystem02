using GymSystem.Entites;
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

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await _memeberRepository.AnyAsync(M => M.Email == createMember.Email)) return false;
            if(await _memeberRepository.AnyAsync(M=>M.Phone==createMember.Phone)) return false;
            var member = new Member()
            {
                Name = createMember.Name,
                Email = createMember.Email,
                Phone = createMember.Phone,
                DateOfBirth = createMember.DateOfBirth,
                Gender = createMember.Gender,
                Address = new Address()
                {
                    BuildingNumber = createMember.BuildingNumber,
                    Street = createMember.Street,
                    City = createMember.City
                }

            };
             return await  _memeberRepository.AddAsync(member) > 0;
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

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
           var member = await _memeberRepository.GetByIdAsync(id, ct);
            if (member is null) return null;
            var memberViewModel = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString("yyyy-MM-dd"),
                Address = $"{member.Address.BuildingNumber}-{member.Address.Street}-{member.Address.City}",
            };

            return memberViewModel;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
           var member = await  _memeberRepository.FirstOrDefultAsync(M => M.Id == id, ct:ct);
            if (member is null) return null;
            var memberViewModel = new UpdateMemberViewModel()
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
               BuildingNumber = member.Address.BuildingNumber,
                Street = member.Address.Street,
                City = member.Address.City

            };
            return memberViewModel;
             
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            var member = await _memeberRepository.FirstOrDefultAsync(M => M.Id == id, true, ct);
            if (member is null) return false;
            if (await _memeberRepository.AnyAsync(M => M.Email == updateMember.Email && M.Id != id, ct)) return false;
            if (await _memeberRepository.AnyAsync(M => M.Phone == updateMember.Phone && M.Id != id, ct)) return false;
            member.Email = updateMember.Email;
            member.Phone = updateMember.Phone;
            member.Address.BuildingNumber = updateMember.BuildingNumber;
            member.Address.Street = updateMember.Street;
            member.Address.City = updateMember.City;
            return await _memeberRepository.UpdateAsync(ct) > 0;

        }
    }
}
