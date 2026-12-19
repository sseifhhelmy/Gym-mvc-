using Gym_mvc_.Entities;
using System.Linq.Expressions;


namespace Gym_mvc_.Repositoires.Interfaces
{
    public interface IPlanRepository : IGenericRepository<Plan>
    {
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? predicate, CancellationToken ct = default);

        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);

    }
}
