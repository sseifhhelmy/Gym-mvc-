using Gym_mvc_.Services.Interfaces;
using Gym_mvc_.ViewModels.Trainers;
using Microsoft.AspNetCore.Mvc;

namespace Gym_mvc_.Controllers
{
    public class TrainersController : Controller
    {
        private readonly ITrainerService _trainerService;
        public TrainersController(ITrainerService trainerService) => _trainerService = trainerService;

        public async Task<IActionResult> Index(CancellationToken ct) => View(await _trainerService.GetAllAsync(ct));

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetDetailsAsync(id, ct);
            if (trainer is not null) return View(trainer);
            TempData["ErrorMessage"] = "Trainer not found.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var error = await _trainerService.CreateAsync(model, ct);
                if (error is null)
                {
                    TempData["SuccessMessage"] = "Trainer created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, error);
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetToUpdateAsync(id, ct);
            if (trainer is not null) return View(trainer);
            TempData["ErrorMessage"] = "Trainer not found.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TrainerToUpdateViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var error = await _trainerService.UpdateAsync(id, model, ct);
                if (error is null)
                {
                    TempData["SuccessMessage"] = "Trainer updated successfully.";
                    return RedirectToAction(nameof(Details), new { id });
                }
                ModelState.AddModelError(string.Empty, error);
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetDetailsAsync(id, ct);
            if (trainer is not null) return View(trainer);
            TempData["ErrorMessage"] = "Trainer not found.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var error = await _trainerService.DeleteAsync(id, ct);
            TempData[error is null ? "SuccessMessage" : "ErrorMessage"] = error ?? "Trainer deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
