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
        public async Task<IActionResult> Create(CreateMemberViewModel createMember,CancellationToken ct = default)
        {
            if(!ModelState.IsValid) return View(createMember);
          var result = await   _memberService.CreateMemberAsync(createMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Member with the same email or phone number already exists.");
                return View(createMember);
            }
            TempData["SuccessMessage"] = "Member created successfully.";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct = default)
         
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }

            return View(member);
        }
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id,UpdateMemberViewModel updateMember,CancellationToken ct = default)
        {
            if(!ModelState.IsValid) return View(updateMember);
           var result = await _memberService.UpdateMemberAsync(id,updateMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update member. Please try again.");
                return View(updateMember);
            }
            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction("Details", new { id = id });
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var memberViewModel = await _memberService.GetMemberDetailsAsync(id, ct);
            if(memberViewModel is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            return View(memberViewModel);
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
          var result = await  _memberService.DeleteMemberAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member deleted successfully.";
                

            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete member. Please try again.";
               
            }
            return RedirectToAction("Index");
        }
    }
}
