using Gym_mvc_.ViewModels.Members;

namespace Gym_mvc_.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default!);

        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default!); 


    }
}
