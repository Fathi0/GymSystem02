using GymSystem.ViewModels;

namespace GymSystem.Services.Interfaces
{
    public interface IMemberShipService
    {
       Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default);
    }
}
