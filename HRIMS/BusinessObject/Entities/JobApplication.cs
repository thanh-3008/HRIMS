using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Entities
{
    public class JobApplication
    {
        [Key]
        public Guid Id { get; set; }
        public Guid JobPostId { get; set; }
        [ForeignKey("JobPostId")]
        public JobPost JobPost { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string LinkCv { get; set; }
        public string? Review { get; set; } // sau khi phỏng vấn
        public JobApplicationStatus Status { get; set; } = JobApplicationStatus.Pending;
        public DateTime AppliedAt { get; set; }
        public DateTime InterviewAt { get; set; }
    }

    public enum JobApplicationStatus
    {
        Pending,
        Interview,
        Accepted,
        Rejected
    }
}
