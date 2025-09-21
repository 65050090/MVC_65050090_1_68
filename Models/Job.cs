using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobFair.Models
{
    public class Job
    {
        [Key]
        [RegularExpression("^[1-9][0-9]{7}$", ErrorMessage = "รหัสงานต้องมี 8 หลัก และตัวแรกห้ามเป็น 0")]
        public string JobId { get; set; } = "";

        [Required, StringLength(200)]
        public string Title { get; set; } = "";

        [Required]
        public string Description { get; set; } = "";

        [Required]
        [ForeignKey(nameof(Company))]
        public string CompanyId { get; set; } = "";

        public Company? Company { get; set; }

        [Required]
        public DateOnly Deadline { get; set; }

        public bool IsOpen { get; set; } = true;

        [Required]
        public JobType JobType { get; set; } = JobType.Normal;
    }
}
