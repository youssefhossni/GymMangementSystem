using GymMangementSystem.VeiwModels.Members;

namespace GymMangementSystem.Services.Interfaces
{
    public interface IMemberService
    {
       Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct= default);
       Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default);
    }
}
