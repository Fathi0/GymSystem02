using GymSystem.ViewModels;
using GymSystem.ViewModels.Plans;

namespace GymSystem.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdatePLanAsync(int id, EditPlanViewModel viewModel, CancellationToken ct = default);
        Task<bool> ToggleActivateAsync(int id, CancellationToken ct = default);

    }
}
