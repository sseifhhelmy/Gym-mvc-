using Gym_mvc_.ViewModels.Trainers;

namespace Gym_mvc_.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllAsync(CancellationToken ct = default);
        Task<TrainerViewModel?> GetDetailsAsync(int id, CancellationToken ct = default);
        Task<string?> CreateAsync(CreateTrainerViewModel model, CancellationToken ct = default);
        Task<TrainerToUpdateViewModel?> GetToUpdateAsync(int id, CancellationToken ct = default);
        Task<string?> UpdateAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default);
        Task<string?> DeleteAsync(int id, CancellationToken ct = default);
    }
}
