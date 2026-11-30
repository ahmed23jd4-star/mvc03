using Microsoft.AspNetCore.Mvc;
using WebApplication2.Repositories;

namespace WebApplication2.Controllers
{
    public class planController : Controller
    {
        // The controller asks for abstractions; the DI container supplies the implementations.
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public planController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        // Index
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var plans = await _planRepository.GetAllPlansAsync(cancellationToken);
            return View(plans);
        }

        #region Edit

        // GET: /plan/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            // 1) id is optional in the URL, so it can be 0: validate before touching the database.
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid plan id.";
                return RedirectToAction(nameof(Index));
            }

            // 2) The plan must exist.
            var plan = await _planRepository.GetPlanByIdAsync(id, cancellationToken);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan not found.";
                return RedirectToAction(nameof(Index));
            }

            // 3) Business rule: an inactive plan can't be edited (hiding the button isn't enough,
            //    the user can type the URL).
            if (!plan.isactive)
            {
                TempData["ErrorMessage"] = "Inactive plans can't be edited.";
                return RedirectToAction(nameof(Index));
            }

            // 4) Business rule: a plan with memberships can't be edited.
            //    NOTE: the membership entity has no EndDate yet, so any membership on the plan locks it.
            var hasMemberships = await _membershipRepository.AnyAsync(m => m.planid == id, cancellationToken);
            if (hasMemberships)
            {
                TempData["ErrorMessage"] = "This plan has memberships, so it can't be edited.";
                return RedirectToAction(nameof(Index));
            }

            // 5) All good: show the form bound to the plan.
            return View(plan);
        }

        #endregion
    }
}
