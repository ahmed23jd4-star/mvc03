using System.Linq.Expressions;
using WebApplication2.entites;

namespace WebApplication2.Repositories
{
    public interface IMembershipRepository
    {
        // Takes a predicate so it can be reused for any condition (same idea as LINQ's Any).
        Task<bool> AnyAsync(Expression<Func<membership, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
