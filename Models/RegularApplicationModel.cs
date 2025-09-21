using System.ComponentModel.DataAnnotations;

namespace JobFair.Models
{
    public class RegularApplicationModel : IValidatableObject
    {
        [Required]
        public string JobId { get; set; } = "";

        [Required, RegularExpression("^[1-9][0-9]{7}$")]
        public string CandidateId { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        public string? Note { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // rule เฉพาะงานปกติ: รับเฉพาะผู้สมัคร "จบแล้ว"
            var db = (Data.AppDbContext)validationContext.GetService(typeof(Data.AppDbContext))!;
            var c = db.Candidates.FirstOrDefault(x => x.CandidateId == CandidateId);
            if (c is null)
                yield return new ValidationResult("ไม่พบบัญชีผู้สมัคร", new[] { nameof(CandidateId) });
            else if (c.Status != CandidateStatus.Graduated)
                yield return new ValidationResult("งานปกติรับเฉพาะผู้สมัครที่จบแล้ว", new[] { nameof(CandidateId) });

            if (c != null && !string.Equals(c.Email, Email, StringComparison.OrdinalIgnoreCase))
                yield return new ValidationResult("อีเมลไม่ตรงกับข้อมูลผู้สมัคร", new[] { nameof(Email) });
        }
    }
}
