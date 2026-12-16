using Gym_mvc_.Entities;
using System.Linq.Expressions;

namespace Gym_mvc_.Repositoires.Interfaces
{
    public interface IMemberRepository
    {

        Task<IEnumerable<Members>> GetAllAsync(CancellationToken ct = default);

        Task<Members?> FirstOrDefaultAsync(Expression<Func<Members, bool>> predicate , bool tracking = false , CancellationToken ct = default);

        Task<Members?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime Now , CancellationToken ct = default); 
    }
}
