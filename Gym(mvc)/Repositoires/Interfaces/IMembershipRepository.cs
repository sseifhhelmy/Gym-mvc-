using Gym_mvc_.Entities;
using System.Linq.Expressions;


namespace Gym_mvc_.Repositoires.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<Membership>
    {

        Task<List<Membership>> GetAllMemberShipWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? predicate =  null, CancellationToken ct = default);

        Task<Membership?> GetLatestForMemberAsync(int memberId, bool tracking = false, CancellationToken ct = default);


    }
}
