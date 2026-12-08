using System.ComponentModel.DataAnnotations;

namespace PROJEKATgAspDotNet.Models
{
    public class ProctoringNode : AuditRecordBase
    {
        [Required]
        [StringLength(100)]
        public string NodeName { get; set; } = string.Empty;

        [StringLength(50)]
        public string Region { get; set; } = "EU-Central";

        public bool IsActive { get; set; } = true;
    }
}