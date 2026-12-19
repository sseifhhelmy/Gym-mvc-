using Gym_mvc_.Entities;
using Gym_mvc_.Views.Membership;

namespace Gym_mvc_.Services.Interfaces
{
    public interface IMembershipService
    {


        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
    }
}
