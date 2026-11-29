namespace exam_system.Domain.Common
{
    public abstract class BaseAuditableEntity<TKey> : BaseEntity<TKey>
    {
        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
