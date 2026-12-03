using GymSystem.Entites;
using GymSystem.Repositores.Classes;
using GymSystem.Repositores.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels;
using GymSystem.ViewModels.Plans;

namespace GymSystem.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public PlanService(IPlanRepository planRepository,IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            var planViewModels = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });
            return planViewModels;
        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return null;
            var flag = await _memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return null;
            var planViewModel = new EditPlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return planViewModel;
        }

        public async Task<bool> ToggleActivateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null) return false;
            var flag = await _memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdateAt = DateTime.Now;
           return await  _planRepository.UpdateAsync(ct)>0;

        }

        public async Task<bool> UpdatePLanAsync(int id, EditPlanViewModel viewModel, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return false;
            var flag = await _memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return false;
            //Apply Updates
            plan.Price = viewModel.Price;
            plan.Description = viewModel.Description;
            plan.DurationDays = viewModel.DurationDays;
            plan.UpdateAt = DateTime.Now;
            //Save Changes
            var result = await _planRepository.UpdateAsync(ct);
            if (result > 0) return true;
            return false;

        }
    }
}
