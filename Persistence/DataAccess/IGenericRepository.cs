
using exam_system.Domain.Common;
using System.Threading;

namespace exam_system.Persistence.DataAccess;

public interface IGenericRepository<T, TKey>
    where T : BaseEntity<TKey>
{
    IQueryable<T> GetAll();

    Task AddAsync(T entity, CancellationToken cancellationToken);
}
