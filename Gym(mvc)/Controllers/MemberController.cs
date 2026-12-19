using Gym_mvc_.Repositoires.Interfaces;
using Gym_mvc_.Services.Interfaces;
using Gym_mvc_.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace Gym_mvc_.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }




        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);

            return View(members);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);

            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";

                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }


        public async Task<IActionResult> Create(int id, CancellationToken ct)
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = await _memberService.CreateMemberAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "A member with the same email or phone number already exists or is not old enough.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member created successfully";
            return RedirectToAction(nameof(Index));




        }

        [HttpGet]
        public async Task<IActionResult> Picture(int id, CancellationToken ct)
        {
            var file = await _memberService.GetPhotoAsync(id, ct);
            return file is null
                ? Redirect(Url.Content("~/assets/images/default-avatar.png"))
                : File(file.Value.Stream, file.Value.ContentType);
        }

        [HttpGet]

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _memberService.UpdateMemberDetailsAsync(id, model, ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "No Changes were saved");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member Updated Successfully.";
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]

        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }


        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Member Deleted Successfully.";
            else
                TempData["ErrorMessage"] = "Member Can not be deleted.";

            return RedirectToAction(nameof(Index));
        }

    }
}
