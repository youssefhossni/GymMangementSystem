using GymMangementSystem.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymMangementSystem.Controllers
{
    public class PlansController:Controller
    {

      // public IActionResult Test()
      // { 
      //     
      //     return View(); 
      //
      // }
      public async Task<IActionResult>Index()
        {
          
            using GymDbContext Context = new GymDbContext();
            var plans = await Context.Plans.ToListAsync();
            return View(plans); // pass plans to veiws

        }
    }
}
