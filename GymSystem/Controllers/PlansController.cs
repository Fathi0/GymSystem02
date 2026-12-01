 using GymSystem.Contexts;
using GymSystem.Repositores.Classes;
using GymSystem.Repositores.Interfaces;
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
         
            return View(plans);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if(plan is null || !plan.IsActive) {
                //TODO
                return RedirectToAction(nameof(Index));
            }
            var flag = await _memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag)
            {
                //TODO
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }
    }
}
