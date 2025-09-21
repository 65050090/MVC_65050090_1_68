using JobFair.Models;

namespace JobFair.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext db)
        {
            if (db.Companies.Any()) return; // seeded

            var companies = new List<Company>
            {
                new Company { CompanyId="10000001", Name="Alpha Tech", Email="hr@alpha.com", Location="Bangkok" },
                new Company { CompanyId="10000002", Name="Beta Soft", Email="hire@beta.com", Location="Chiang Mai" }
            };
            db.Companies.AddRange(companies);

            var jobs = new List<Job>
            {
                new Job { JobId="20000001", Title="Backend Developer", Description="C#/.NET", CompanyId="10000001",
                          Deadline=DateOnly.FromDateTime(DateTime.Today.AddDays(30)), IsOpen=true, JobType=JobType.Normal },
                new Job { JobId="20000002", Title="Frontend Developer (Co-op)", Description="React/Co-op", CompanyId="10000001",
                          Deadline=DateOnly.FromDateTime(DateTime.Today.AddDays(25)), IsOpen=true, JobType=JobType.Coop },
                new Job { JobId="20000003", Title="Data Analyst", Description="SQL, Power BI", CompanyId="10000001",
                          Deadline=DateOnly.FromDateTime(DateTime.Today.AddDays(40)), IsOpen=true, JobType=JobType.Normal },
                new Job { JobId="20000004", Title="QA Engineer", Description="Manual/Auto Test", CompanyId="10000001",
                          Deadline=DateOnly.FromDateTime(DateTime.Today.AddDays(10)), IsOpen=false, JobType=JobType.Normal },
                new Job { JobId="20000005", Title="ML Intern (Co-op)", Description="Python, ML", CompanyId="10000001",
                          Deadline=DateOnly.FromDateTime(DateTime.Today.AddDays(20)), IsOpen=true, JobType=JobType.Coop },

                new Job { JobId="20000006", Title="Full-stack Dev", Description="ASP.NET/React", CompanyId="10000002",
                          Deadline=DateOnly.FromDateTime(DateTime.Today.AddDays(35)), IsOpen=true, JobType=JobType.Normal },
                new Job { JobId="20000007", Title="DevOps Engineer", Description="CI/CD, Docker", CompanyId="10000002",
                          Deadline=DateOnly.FromDateTime(DateTime.Today.AddDays(15)), IsOpen=true, JobType=JobType.Normal },
                new Job { JobId="20000008", Title="Cybersecurity Co-op", Description="SOC/Co-op", CompanyId="10000002",
                          Deadline=DateOnly.FromDateTime(DateTime.Today.AddDays(22)), IsOpen=true, JobType=JobType.Coop },
                new Job { JobId="20000009", Title="Mobile Developer", Description="Flutter", CompanyId="10000002",
                          Deadline=DateOnly.FromDateTime(DateTime.Today.AddDays(28)), IsOpen=false, JobType=JobType.Normal },
                new Job { JobId="20000010", Title="Data Engineer (Co-op)", Description="ETL/Co-op", CompanyId="10000002",
                          Deadline=DateOnly.FromDateTime(DateTime.Today.AddDays(18)), IsOpen=true, JobType=JobType.Coop },
            };
            db.Jobs.AddRange(jobs);

            var candidates = Enumerable.Range(1, 10).Select(i => new Candidate
            {
                CandidateId = (30000000 + i).ToString(),
                FirstName = $"Student{i}",
                LastName = "User",
                Email = $"student{i}@mail.com",
                Status = i % 2 == 0 ? CandidateStatus.Studying : CandidateStatus.Graduated
            }).ToList();
            db.Candidates.AddRange(candidates);

            db.SaveChanges();
        }
    }
}
