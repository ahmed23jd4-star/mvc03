using Microsoft.EntityFrameworkCore;
using WebApplication2.context;
using WebApplication2.entites;

namespace WebApplication2.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly gymdbcontext _dbcontext;

        // The DI container creates the DbContext and injects it here.
        public PlanRepository(gymdbcontext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<IEnumerable<plan>> GetAllPlansAsync(CancellationToken cancellationToken = default)
        {
            return await _dbcontext.plans
                                   .AsNoTracking()
                                   .ToListAsync(cancellationToken);
        }

        public async Task<plan?> GetPlanByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            // FindAsync looks in the change tracker (memory) first, then the database.
            // First argument is the params array of primary key values.
            return await _dbcontext.plans.FindAsync(new object[] { id }, cancellationToken);
        }
    }
}
