using System.ComponentModel.DataAnnotations;

namespace JobFair.Models
{
    public class Candidate
    {
        [Key]
        [RegularExpression("^[1-9][0-9]{7}$", ErrorMessage = "รหัสผู้สมัครต้องมี 8 หลัก และตัวแรกห้ามเป็น 0")]
        public string CandidateId { get; set; } = "";

        [Required, StringLength(100)]
        public string FirstName { get; set; } = "";

        [Required, StringLength(100)]
        public string LastName { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public CandidateStatus Status { get; set; }

        public string? Grade { get; set; }

    }
}
