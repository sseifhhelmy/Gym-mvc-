using Gym_mvc_.Services.Interfaces;
using Gym_mvc_.ViewModels.Sessions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym_mvc_.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;
        public SessionController(ISessionService sessionService) => _sessionService = sessionService;

        public async Task<IActionResult> Index(CancellationToken ct) => View(await _sessionService.GetAllAsync(ct));

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var model = await _sessionService.GetDetailsAsync(id, ct);
            if (model is not null) return View(model);
            TempData["ErrorMessage"] = "Session not found.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await PopulateTrainersAsync(null, ct);
            return View(new CreateSessionViewModel { StartDate = DateTime.Now.AddDays(1), EndDate = DateTime.Now.AddDays(1).AddHours(1), Capacity = 10 });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var error = await _sessionService.CreateAsync(model, ct);
                if (error is null) { TempData["SuccessMessage"] = "Session scheduled successfully."; return RedirectToAction(nameof(Index)); }
                ModelState.AddModelError(string.Empty, error);
            }
            await PopulateTrainersAsync(model.TrainerId, ct);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var model = await _sessionService.GetToUpdateAsync(id, ct);
            if (model is null) { TempData["ErrorMessage"] = "Only upcoming sessions can be edited."; return RedirectToAction(nameof(Index)); }
            await PopulateTrainersAsync(model.TrainerId, ct);
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var error = await _sessionService.UpdateAsync(id, model, ct);
                if (error is null) { TempData["SuccessMessage"] = "Session updated successfully."; return RedirectToAction(nameof(Details), new { id }); }
                ModelState.AddModelError(string.Empty, error);
            }
            await PopulateTrainersAsync(model.TrainerId, ct);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var model = await _sessionService.GetDetailsAsync(id, ct);
            if (model is null || model.Status != "Upcoming") { TempData["ErrorMessage"] = "Only upcoming sessions can be deleted."; return RedirectToAction(nameof(Index)); }
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var error = await _sessionService.DeleteAsync(id, ct);
            TempData[error is null ? "SuccessMessage" : "ErrorMessage"] = error ?? "Session deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateTrainersAsync(int? selectedId, CancellationToken ct) =>
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersAsync(ct), "Id", "Name", selectedId);
    }
}
