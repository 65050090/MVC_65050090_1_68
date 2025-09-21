using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobFair.Models
{
    public class Application
    {
        public int Id { get; set; }

        [Required, ForeignKey(nameof(Job))]
        public string JobId { get; set; } = "";
        public Job? Job { get; set; }

        [Required, ForeignKey(nameof(Candidate))]
        public string CandidateId { get; set; } = "";
        public Candidate? Candidate { get; set; }

        [Required]
        public DateTimeOffset AppliedAt { get; set; }

        public string? Note { get; set; }
    }
}
