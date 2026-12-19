using GymMangementSystem.Contexts;
using GymMangementSystem.Entities;
using GymMangementSystem.Respository.Classes;
using GymMangementSystem.Respository.Interface;
using GymMangementSystem.Services.Interfaces;
using GymMangementSystem.VeiwModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymMangementSystem.Controllers
{
    public class PlansController:Controller
    {
       
        private readonly IPlanService _planService;

        public PlansController(IPlanService planService)
        {
           _planService = planService;
        }
        [HttpGet]
        public async Task<IActionResult>Index(CancellationToken ct=default)
        {
            var planViewModels = await _planService.GetAllPlansAsync(ct);



            return View(planViewModels); // pass plans to veiws

        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct=default)
        {

          var ViewModel= await _planService.GetPlanToUpdateAsync(id,ct);
            if(ViewModel is null)
            {
                TempData["ErrorMessage"] = "This Plan Can't Be Updated";
                return RedirectToAction(nameof(Index));
            }

             return View(ViewModel);
       
                }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public  async Task<IActionResult> Edit([FromRoute]int id ,UpdatePlanViewModel updatedPlan,CancellationToken ct=default)
        {
            if(!ModelState.IsValid) return View(updatedPlan);

            var result =await _planService.UpdatePlanAsync(id,updatedPlan,ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(String.Empty, "Plan Failed To Updated");
                return View(updatedPlan);
            }
        }
        [HttpPost]
        public async Task<IActionResult> ToggleStatusAsync(int id, CancellationToken ct = default)
        {
          var result= await _planService.ToggleActivationAsync(id,ct);
            if (result)
                TempData["SuccessMessage"] = "Plan Status Changed";
            else
                TempData["ErrorMessage"] = " Failed To  Changed Plan Status ";
                            return RedirectToAction(nameof(Index));

        }
    }
}
