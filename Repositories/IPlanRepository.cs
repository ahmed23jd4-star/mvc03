using WebApplication2.entites;

namespace WebApplication2.Repositories
{
    // Contract: the controller depends on this abstraction, not on PlanRepository.
    public interface IPlanRepository
    {
        Task<IEnumerable<plan>> GetAllPlansAsync(CancellationToken cancellationToken = default);

        // Nullable: there may be no plan with this id.
        Task<plan?> GetPlanByIdAsync(int id, CancellationToken cancellationToken = default);
    }
}
