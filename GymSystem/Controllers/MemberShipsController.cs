using GymSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers
{
    public class MemberShipsController:Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MemberShipsController(IMemberShipService memberShipService)
        {
            this._memberShipService = memberShipService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
           var memberShips = await _memberShipService.GetAllMemberShipsAsync(ct);
            return View(memberShips);
        }
    }
}
