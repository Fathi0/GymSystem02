using GymSystem.ViewModels.Members;

namespace GymSystem.Services.Interfaces
{
    public interface IMemberService
    {
       Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
    }
}
