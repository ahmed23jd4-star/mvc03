using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using WebApplication2.context;
using WebApplication2.entites;

namespace WebApplication2.Repositories
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly gymdbcontext _dbcontext;

        public MembershipRepository(gymdbcontext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<bool> AnyAsync(Expression<Func<membership, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbcontext.memberships.AnyAsync(predicate, cancellationToken);
        }
    }
}
