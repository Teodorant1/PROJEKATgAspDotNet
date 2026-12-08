namespace PROJEKATgAspDotNet.Models
{
    public abstract class AuditRecordBase
    {
        public int Id { get; set; }
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}