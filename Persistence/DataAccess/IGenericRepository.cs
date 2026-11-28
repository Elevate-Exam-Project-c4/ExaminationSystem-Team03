using exam_system.Domain.Common;

namespace exam_system.Persistence.DataAccess;

public interface IGenericRepository<T, TKey> where T : BaseEntity<TKey>
{
}
