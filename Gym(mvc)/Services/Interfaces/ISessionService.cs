using Gym_mvc_.ViewModels.Sessions;

namespace Gym_mvc_.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllAsync(CancellationToken ct = default);
        Task<SessionViewModel?> GetDetailsAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersAsync(CancellationToken ct = default);
        Task<string?> CreateAsync(CreateSessionViewModel model, CancellationToken ct = default);
        Task<UpdateSessionViewModel?> GetToUpdateAsync(int id, CancellationToken ct = default);
        Task<string?> UpdateAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default);
        Task<string?> DeleteAsync(int id, CancellationToken ct = default);
    }
}
