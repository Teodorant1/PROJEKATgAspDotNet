using System.ComponentModel.DataAnnotations;

namespace PROJEKATgAspDotNet.Models
{
    public class ProctoringInquiryType
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}