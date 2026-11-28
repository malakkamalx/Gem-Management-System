using Gem_Management_System.Data;
using Gem_Management_System.Repositry_Pattern.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Gem_Management_System.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        public PlanController(IPlanRepository planRepository) { 
        _planRepository = planRepository;
        }

        // GET: /Plan/Index
        public async Task<IActionResult> Index()
        {
           var Plans=await _planRepository.GetAllAsync();
            return View(Plans);
        }

        //Get/Plan/Edit/{id}
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id<=0)
            {
                return RedirectToAction(nameof(Index));
            }
            var plan =await _planRepository.GetByIdAsync(id);
            if (plan==null)
            {
                return NotFound();
            }
            if (!plan.IsActive||await _planRepository.HasActiveOrUpcomingMembershipAsync(id))
            {
                TempData["Errir"] = "This plan cannot be edited while it is inactive or has active/upcoming memberships.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Title = "Edit Plan";

            return View(plan);
        }

        
    }
}
