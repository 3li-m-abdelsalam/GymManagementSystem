using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace GymManagementSystem.Controllers
{
    public class PlansController : Controller
    {
        //public IActionResult Test()
        //{
        //    return View();
        //}
        private IPlanRepository _planRepository;
        private IMemberShipRepository _memberShipRepository;

        public PlansController(IPlanRepository planRepository, IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            var planViewModels = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationInDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });
            return View(planViewModels);
        }

        [HttpGet] // take the data from the database and show it in the view 
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)

        {
          var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            { 
             return RedirectToAction(nameof(Index));

            }
          var flage = await _memberShipRepository.AnyAsync(M => M.Id == id && M.EndDate > DateTime.Now, ct);
            if (flage)
            {
                return RedirectToAction(nameof(Index));
            }
            var PlanViewModel = new EditPlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationInDays = plan.DurationDays,
                Price = plan.Price
            };

            return View(PlanViewModel);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit(int id,EditPlanViewModel plan, CancellationToken ct = default)
        {

            if (!ModelState.IsValid) { return View(plan); }



            var planFormDb = await _planRepository.GetByIdAsync(id, ct);

            if (planFormDb is null || !planFormDb.IsActive)
            {
                return RedirectToAction(nameof(Index));

            }
            var flage = await _memberShipRepository.AnyAsync(M => M.Id == id && M.EndDate > DateTime.Now, ct);
            if (flage)
            {
                return RedirectToAction(nameof(Index));
            }
            planFormDb.Price = plan.Price;
            planFormDb.Description = plan.Description;
            planFormDb.DurationDays= plan.DurationInDays;
            planFormDb.UpdatedAt = DateTime.Now;
            var result = await _planRepository.UpdateAsync(ct);
            if(result > 0)
            {
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string .Empty,"faild to edit plan");
            return View(plan);
        }
    }
}
