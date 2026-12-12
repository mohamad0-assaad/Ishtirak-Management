
using Ishtirak.Domains.Entities.Base;
using Ishtirak.Domains.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Ishtirak.MSSQL.Data.Repositories
{
    public class Repository<T> : IRepository<T>
        where T : BaseEntity
    {
        private readonly MyDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(MyDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }


        public async Task AddAsync(
            T entity,
            CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(entity, cancellationToken);
        }

        public async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(
                cancellationToken);
        }


        public async Task<T?> GetOneByFilter(
            Expression<Func<T, bool>> predicate,
            string includeProperties,
            CancellationToken cancellationToken = default)
        {
            IQueryable<T> query = _dbSet
                .Where(x => !x.IsDeleted)
                .Where(predicate);

            if (!string.IsNullOrWhiteSpace(includeProperties))
            {
                foreach (var property in includeProperties.Split(
                    ',', StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(property.Trim());
                }
            }

            return await query.FirstOrDefaultAsync(
                cancellationToken);
        }



        public async Task<List<T>> GetAllAsync(
            CancellationToken cancellationToken = default,
            string includeProperties = "")
        {
            IQueryable<T> query = _dbSet
                .Where(x => !x.IsDeleted);

            if (!string.IsNullOrWhiteSpace(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(
                    ',', StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty.Trim());
                }
            }

            return await query.ToListAsync(cancellationToken);
        }



        public async Task ExecuteInTransactionAsync(
            Func<CancellationToken, Task> operation,
            CancellationToken cancellationToken = default)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable,
                    cancellationToken);

            try
            {
                await operation(cancellationToken);

                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }
        }


    }

}
