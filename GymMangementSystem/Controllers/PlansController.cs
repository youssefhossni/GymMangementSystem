using GymMangementSystem.Contexts;
using GymMangementSystem.Respository.Classes;
using GymMangementSystem.Respository.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymMangementSystem.Controllers
{
    public class PlansController:Controller
    {
        private readonly IPlanRespository _planRespository;
        public PlansController(IPlanRespository planRespository)
        {
            _planRespository=planRespository;
        }
        [HttpGet]
        public async Task<IActionResult>Index(CancellationToken ct=default)
        {
          var plans= await _planRespository.GetAllAsync(ct); //Ht5osh 3la fc el Getallasync bs m3rfsh elegwaha h3rfo 3n tari2 el object bta3 new plan repository
            //using GymDbContext Context = new GymDbContext();
            return View(plans); // pass plans to veiws

        }
    }
}
