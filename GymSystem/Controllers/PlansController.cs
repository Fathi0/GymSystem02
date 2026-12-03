using GymSystem.Contexts;
using GymSystem.Entites;
using GymSystem.Repositores.Classes;
using GymSystem.Repositores.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Controllers
{
    public class PlansController:Controller
    {

        private readonly IPlanService _planService;
        public PlansController(IPlanService planService)
        {
            _planService = planService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
           var planViewModels = await _planService.GetAllPlansAsync(ct);
            return View(planViewModels);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct = default)
        {
          var viewModel = await _planService.GetPlanToUpdateAsync(id, ct);
            if(viewModel is null)
            {
                TempData["ErrorMessage"] = "Plan not found or inactive or has active memberships.";
                return RedirectToAction("Index");
            } 
            return View(viewModel);
        }
        [HttpPost]
        public async  Task<IActionResult> Edit(int id,EditPlanViewModel plan,CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(plan);
            var result = await _planService.UpdatePLanAsync(id,plan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed to Edit the plan.");
                return View(plan);
            }
        }
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id,CancellationToken ct = default)
        {
           var result =await _planService.ToggleActivateAsync(id, ct);
            if(result)
                TempData["SuccessMessage"] = "Plan status Changed successfully.";
            else
                TempData["ErrorMessage"] = "Failed to change the plan status. It might have active memberships.";
            return RedirectToAction("Index");
        }
    }
}
