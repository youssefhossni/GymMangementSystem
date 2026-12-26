using GymMangementSystem.Services.Interfaces;
using GymMangementSystem.VeiwModels.Members;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymMangementSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await _memberService.GetAllMembersAsync(ct);
            return View(result);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var result = await _memberService.GetMemberDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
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
        public async Task<IActionResult> Create(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(createMember);
            var result = await _memberService.CreateMemberAsync(createMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Email Or Phone already exists");
                return View(createMember);

            }

            TempData["SuccessMessage"] = "Member Created Successfully";
            return RedirectToAction("Index");

        }
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default) 
        {
          var member=await _memberService.GetMemberToUpdateAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction("Index");
            }
            return View(member);
    
        }
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id,UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(updateMember);
         var result=await  _memberService.UpdateMemberAsync(id, updateMember, ct);
            if(!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to Update member.");

                return View(updateMember);
            }
            TempData["SuccessMessage"] = "Member updated successfully.";

            return RedirectToAction("Details", new {id=id});
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {   
          var memberViewModel=await _memberService.GetMemberDetailsAsync(id, ct);
            if (memberViewModel is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction("Index");
            }
            return View(memberViewModel);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)

        {
         var result = await _memberService.DeleteMemberAsync(id, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Member deleted successfully.";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete member.";
                

            }
            return RedirectToAction("Index");
        }


}
}
