using Gem_Management_System.Data;
using Gem_Management_System.Entities;
using Gem_Management_System.Repositry_Pattern.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gem_Management_System.Repositry_Pattern.Repositry
{
    public class PlanRepository : IPlanRepository
    {
         private readonly GemDbContext _context;

         public PlanRepository(GemDbContext context)
         {
             _context = context;
         }
        public async Task <List<Plan>> GetAllAsync()
        {
            return await _context.Plans.ToListAsync();
        }

        public async Task<Plan?> GetByIdAsync(int id)
        {
            return await _context.Plans.FindAsync(id);
        }

        public async Task<bool> HasActiveOrUpcomingMembershipAsync(int id)
        {
            return await _context.MemberShips.AnyAsync(
                m => m.PlanId == id && m.EndDate >= DateTime.Now);
        }
    }
}
