using GymSystem.Contexts;
using GymSystem.Repositores.Classes;
using GymSystem.Repositores.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Controllers
{
    public class PlansController:Controller
    {
       private readonly IPlanRepository planRepository = new PlanRepository();
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var plans = await planRepository.GetAllAsync(ct);
         
            return View(plans);
        }
    }
}
