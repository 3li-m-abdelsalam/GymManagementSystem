using GymManagementSystem.Configurations;
using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate,CancellationToken ct = default);
    }
}
