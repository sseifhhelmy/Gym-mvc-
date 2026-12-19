using Gym_mvc_.Entities;
using Gym_mvc_.ViewModels.Membership;
using Gym_mvc_.Views.Membership;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym_mvc_.Services.Interfaces
{
    public interface IMembershipService
    {


        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);

        Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync( CancellationToken ct = default);

        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);

        Task<string?> CreateMembershipAsync(Gym_mvc_.ViewModels.Memberships.CreateMembershipViewModel model, CancellationToken ct = default);

        Task<string?> CancelMembershipAsync(int membershipId, CancellationToken ct = default);
    }
}
