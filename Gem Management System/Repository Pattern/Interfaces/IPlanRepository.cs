using Gem_Management_System.Entities;

namespace Gem_Management_System.Repositry_Pattern.Interfaces
{
    public interface IPlanRepository
    {
        Task< List<Plan> >GetAllAsync();
        Task<Plan?> GetByIdAsync(int id);

        Task<bool> HasActiveOrUpcomingMembershipAsync(int id);
    }
}
