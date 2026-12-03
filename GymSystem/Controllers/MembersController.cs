using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;
        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
           var result = await _memberService.GetAllMembersAsync(ct);
            return View(result);
        }
        public async Task<IActionResult> Details(int id , CancellationToken ct = default)
        {
           var result = await _memberService.GetMemberDetailsAsync(id, ct);
            if(result is null)
            {
                TempData["ErrorMessage"] = $"Member with Id {id} not found.";
                return RedirectToAction("Index");
            }
            return View(result);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreateMemberViewModel createMember,CancellationToken ct = default)
        {
            return View();
        }
    }
}
