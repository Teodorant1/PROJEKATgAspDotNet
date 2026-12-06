using System.ComponentModel.DataAnnotations;

namespace PROJEKATgAspDotNet.Models
{
    public class ContactFormViewModel
    {
        [Required(ErrorMessage = "Exam subject / title is required.")]
        [StringLength(150)]
        [Display(Name = "EXAM SUBJECT / TITLE")]
        public string ExamSubject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(150)]
        [Display(Name = "EMAIL ADDRESS")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "INQUIRY TYPE")]
        public int SelectedInquiryTypeId { get; set; }

        [Required(ErrorMessage = "Proctoring message is required.")]
        [StringLength(2000)]
        [Display(Name = "PROCTORING MESSAGE")]
        public string Message { get; set; } = string.Empty;
    }
}