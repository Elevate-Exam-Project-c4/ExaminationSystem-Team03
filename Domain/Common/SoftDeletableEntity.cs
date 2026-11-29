namespace exam_system.Domain.Common
{
    public class SoftDeletableEntity<TKey> : BaseAuditableEntity<TKey>
    {
        public DateTime? DeletedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
     
}
