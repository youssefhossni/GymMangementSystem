using GymMangementSystem.Contexts;
using GymMangementSystem.Entities;
using GymMangementSystem.Respository.Classes;
using GymMangementSystem.Respository.Interface;
using GymMangementSystem.VeiwModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymMangementSystem.Controllers
{
    public class PlansController:Controller
    {
        private readonly IPlanRespository _planRespository;
        private readonly IMembershipRepository _membershipRepository;
        public PlansController(IPlanRespository planRespository, IMembershipRepository membershipRepository)
        {
            _planRespository=planRespository;
             _membershipRepository=membershipRepository;
        }
        [HttpGet]
        public async Task<IActionResult>Index(CancellationToken ct=default)
        {
          var plans= await _planRespository.GetAllAsync(ct); //Ht5osh 3la fc el Getallasync bs m3rfsh elegwaha h3rfo 3n tari2 el object bta3 new plan repository

            var planViewModels = plans.Select(P => new PlanViewModel()
            { 
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                IsActive = P.IsActive,
                Price = P.Price
            
            
            });




            return View(planViewModels); // pass plans to veiws

        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct=default)
        {
       var plan= await _planRespository.GetbyIdAsync(id,ct);
          
            if (plan is null || !plan.IsActive)
            {
                TempData["ErorrMessage"] = "This Plan Can't Be Updated";
                return RedirectToAction(nameof(Index));
            }
          var HasCurrentMembershipAsync = await _membershipRepository.AnyAsync(M=>M.PlanId==id&M.EndDate>DateTime.Now,ct);
            if(HasCurrentMembershipAsync)
            {
                TempData["ErorrMessage"] = "This Plan Can't Be Updated";

                return RedirectToAction(nameof(Index));

             }

            //plan ---->Casting---->EditPlanViewModel
            //Mapping

            var planViewModel = new EditPlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,

            };

             return View(planViewModel);
       
                }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public  async Task<IActionResult> Edit([FromRoute]int id ,EditPlanViewModel editplan,CancellationToken ct=default)
        {
            if(!ModelState.IsValid) return View(editplan);
            

            var plan = await _planRespository.GetbyIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {
                TempData["ErorrMessage"] = "This Plan Can't Be Updated";
                return RedirectToAction(nameof(Index));
            }
            var HasCurrentMembershipAsync = await _membershipRepository.AnyAsync(M => M.PlanId == id & M.EndDate > DateTime.Now, ct);
            if (HasCurrentMembershipAsync)
            {
                TempData["ErorrMessage"] = "This Plan Can't Be Updated";
                return RedirectToAction(nameof(Index));

            }
            //apply update
             plan.Price = editplan.Price;
             plan.Description = editplan.Description;
             plan.DurationDays = editplan.DurationDays;
            plan.UpdateAt = DateTime.Now;

            //save change 
           var result= await _planRespository.UpdateAsync(ct);
            if (result > 0)
            {
                //sucess message
                TempData["SucessMessage"] = "Plan Updated Successfully";

                return RedirectToAction(nameof(Index));

            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed To Edit Plan!");
                return View(editplan);
            }
        }   
 }
}
