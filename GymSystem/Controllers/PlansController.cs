using GymSystem.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Controllers
{
    public class PlansController:Controller
    {
        private GymDbContext dbContext = new();
        public async Task<IActionResult> Index()
        {
           
           var plans = await dbContext.plans.ToListAsync();
            return View(plans);
        }
    }
}
