using System.ComponentModel.DataAnnotations;

namespace JobFair.Models
{
    public class Company
    {
        [Key]
        [RegularExpression("^[1-9][0-9]{7}$", ErrorMessage = "รหัสบริษัทต้องมี 8 หลัก และตัวแรกห้ามเป็น 0")]
        public string CompanyId { get; set; } = "";

        [Required, StringLength(200)]
        public string Name { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, StringLength(200)]
        public string Location { get; set; } = "";

        public ICollection<Job> Jobs { get; set; } = new List<Job>();
    }
}
