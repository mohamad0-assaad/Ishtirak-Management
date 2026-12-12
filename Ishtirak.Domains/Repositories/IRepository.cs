
using Ishtirak.Domains.Entities.Base;
using System.Linq.Expressions;

namespace Ishtirak.Domains.Repositories
{
    public interface IRepository<T> where T : BaseEntity
    {
        Task<T?> GetOneByFilter(
            Expression<Func<T, bool>> predicate,
            string includeProperties,
            CancellationToken cancellationToken = default);

        Task AddAsync(
            T entity,
            CancellationToken cancellationToken = default);

        Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default);



        Task<List<T>> GetAllAsync(
            CancellationToken cancellationToken = default,
            string includeProperties = "");



        Task ExecuteInTransactionAsync(
            Func<CancellationToken, Task> operation,
            CancellationToken cancellationToken = default);

    }
}
