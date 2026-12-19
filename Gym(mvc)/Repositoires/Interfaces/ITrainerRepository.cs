using Gym_mvc_.Entities;

namespace Gym_mvc_.Repositoires.Interfaces
{
    public interface ITrainerRepository : IGenericRepository<Trainer>
    {
        Task<Trainer?> GetWithSessionsAsync(int id, bool tracking = false, CancellationToken ct = default);
    }
}
