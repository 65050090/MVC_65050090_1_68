using System.ComponentModel.DataAnnotations;

namespace JobFair.Models
{
    public class CoopApplicationModel : IValidatableObject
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
            // rule เฉพาะ co-op: รับเฉพาะผู้สมัครสถานะ "กำลังศึกษา"
            var db = (Data.AppDbContext)validationContext.GetService(typeof(Data.AppDbContext))!;
            var c = db.Candidates.FirstOrDefault(x => x.CandidateId == CandidateId);
            if (c is null)
                yield return new ValidationResult("ไม่พบบัญชีผู้สมัคร", new[] { nameof(CandidateId) });
            else if (c.Status != CandidateStatus.Studying)
                yield return new ValidationResult("ตำแหน่งสหกิจรับเฉพาะผู้ที่กำลังศึกษา", new[] { nameof(CandidateId) });

            // email check ตรงกับผู้สมัคร
            if (c != null && !string.Equals(c.Email, Email, StringComparison.OrdinalIgnoreCase))
                yield return new ValidationResult("อีเมลไม่ตรงกับข้อมูลผู้สมัคร", new[] { nameof(Email) });
        }
    }
}
