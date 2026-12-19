using Gym_mvc_.Services.Interfaces;
using Gym_mvc_.ViewModels.Memberships;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym_mvc_.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;
        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }


        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
        {
            await PopulateDropDownsAsync(ct);

            return View(new CreateMembershipViewModel()
            {
                MemberId = memberId ?? 0,StartDate = DateTime.Today
            });
        }

        private async Task PopulateDropDownsAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList( await _membershipService.GetPlansForDropDownAsync(ct),"Id", "Name");

            ViewBag.Members = new SelectList( await _membershipService.GetMembersForDropDownAsync(ct), "Id", "Name");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var error = await _membershipService.CreateMembershipAsync(model, ct);
                if (error is null)
                {
                    TempData["SuccessMessage"] = "Membership created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, error);
            }

            await PopulateDropDownsAsync(ct);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct)
        {
            var error = await _membershipService.CancelMembershipAsync(id, ct);
            TempData[error is null ? "SuccessMessage" : "ErrorMessage"] = error ?? "Membership cancelled successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
