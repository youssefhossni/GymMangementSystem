using GymMangementSystem.Respository.Interface;
using GymMangementSystem.Services.Interfaces;
using GymMangementSystem.VeiwModels.Members;

namespace GymMangementSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members=await _memberRepository.GetAllAsync(ct);
          var memberViewModels = members.Select(M => new MemberViewModel()
            {
                Id = M.Id,
                Name = M.Name,
                Email = M.Email,
                Phone = M.Phone,
                Gender=M.Gender.ToString()
            });
            return memberViewModels;
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
           var member=await _memberRepository.GetByIdAsync(id, ct);
            if (member is null) return null;
            var memberViewModel = new MemberDetailsViewModel()
            {
                Id= member.Id,
                Name= member.Name,
                Phone= member.Phone,
                Email= member.Email,
                Gender=member.Gender.ToString(),
                DateOfBirth=member.DateOfBirth.ToString(),
                Address=$"{member.Address.BuildingNumber} - {member.Address.Street}-{member.Address.City}",
 
            };
            return memberViewModel;
        }
    }
}
