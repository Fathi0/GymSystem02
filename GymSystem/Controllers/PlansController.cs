 using GymSystem.Contexts;
using GymSystem.Entites;
using GymSystem.Repositores.Classes;
using GymSystem.Repositores.Interfaces;
using GymSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Controllers
{
    public class PlansController:Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;
        public PlansController(IPlanRepository planRepository,
            IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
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
            return View(planViewModels);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if(plan is null || !plan.IsActive) {
                //TODO
                TempData["ErrorMessage"] = "Plan not found or inactive.";
                return RedirectToAction(nameof(Index));
            }
            var flag = await _memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag)
            {
                //TODO
                TempData["ErrorMessage"] = "Cannot edit plan with active memberships.";
                return RedirectToAction(nameof(Index));
            }
            var planViewModel = new EditPlanViewModel()
            {
                PlanName = plan.Name ,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return View(planViewModel);
        }
        [HttpPost]
        public async  Task<IActionResult> Edit(int id,EditPlanViewModel plan,CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(plan);
            var planFromDb = await _planRepository.GetByIdAsync(id, ct);

            if (planFromDb is null || !planFromDb.IsActive)
            {
                //TODO
                TempData["ErrorMessage"] = "Plan not found or inactive.";

                return RedirectToAction(nameof(Index));
            }
            var flag = await _memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag)
            {
                //TODO
                TempData["ErrorMessage"] = "Cannot edit plan with active memberships.";

                return RedirectToAction(nameof(Index));
            }
            //Apply Updates
            planFromDb.Price = plan.Price;
            planFromDb.Description = plan.Description;
            planFromDb.DurationDays = plan.DurationDays;
            planFromDb.UpdateAt = DateTime.Now;
            //Save Changes
            var result = await  _planRepository.UpdateAsync(ct);
            if (result > 0)
            {
                //success
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, "Failed to Edit the plan.");
            return View(plan);
        }
    }
}
