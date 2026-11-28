using exam_system.Domain.Common;

namespace exam_system.Persistence.DataAccess;

public class GenericRepository<T, TKey> : IGenericRepository<T, TKey> where T : BaseEntity<TKey>
{
}
