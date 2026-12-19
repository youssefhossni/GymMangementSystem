using GymMangementSystem.Respository.Classes;
using GymMangementSystem.Respository.Interface;
using GymMangementSystem.Services.Interfaces;
using GymMangementSystem.VeiwModels;

namespace GymMangementSystem.Services.classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRespository _planRespository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRespository planRespository,IMembershipRepository membershipRepository)
        {
            _planRespository = planRespository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            //Get plan from db
            //Mapping
            var plans= await _planRespository.GetAllAsync(ct); 
            var planViewModels = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                IsActive = P.IsActive,
                Price = P.Price


            });
            return planViewModels;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRespository.GetbyIdAsync(id, ct);

            if (plan is null || !plan.IsActive) return null;
            
            var HasCurrentMembershipAsync = await _membershipRepository.AnyAsync(M => M.PlanId == id & M.EndDate > DateTime.Now, ct);
            if (HasCurrentMembershipAsync) return  null;

            var ViewModel = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,

            };
            return ViewModel;

        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRespository.GetbyIdAsync(id, ct);

            if (plan is null) return false;

            var HasCurrentMembershipAsync = await _membershipRepository.AnyAsync(M => M.PlanId == id & M.EndDate > DateTime.Now, ct);
            if (HasCurrentMembershipAsync) return false;
            plan.IsActive = !plan.IsActive;//3shan lw false a5liha true lma a click we el 3ks
            plan.UpdateAt= DateTime.Now;
           return await _planRespository.UpdateAsync(ct)>0;
            
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel viewModel, CancellationToken ct = default)
        {
            var plan = await _planRespository.GetbyIdAsync(id, ct);

            if (plan is null || !plan.IsActive) return false;

            var HasCurrentMembershipAsync = await _membershipRepository.AnyAsync(M => M.PlanId == id & M.EndDate > DateTime.Now, ct);
            if (HasCurrentMembershipAsync) return false;

            plan.Price = viewModel.Price;
            plan.Description = viewModel.Description;
            plan.DurationDays = viewModel.DurationDays;
            plan.UpdateAt= DateTime.Now;

          var result= await  _planRespository.UpdateAsync(ct);
            if(result>0)return true;
            return false;

        }
    }
}
