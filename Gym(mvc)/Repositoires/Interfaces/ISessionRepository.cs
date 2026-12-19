using Gym_mvc_.Entities;

namespace Gym_mvc_.Repositoires.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<List<Session>> GetAllWithTrainerAsync(CancellationToken ct = default);
        Task<Session?> GetWithTrainerAsync(int id, bool tracking = false, CancellationToken ct = default);
        Task<bool> HasTrainerOverlapAsync(int trainerId, DateTime startDate, DateTime endDate, int? excludedSessionId = null, CancellationToken ct = default);
    }
}
