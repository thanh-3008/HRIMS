using BusinessObject.Entities;
using BusinessObject.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HRIMS.Controllers
{
    public class JobApplicationController : Controller
    {
        private readonly IJobApplicationRepository _jobApplicationRepository;

        public JobApplicationController(IJobApplicationRepository jobApplicationRepository)
        {
            _jobApplicationRepository = jobApplicationRepository;
        }

        [HttpPost]
        public async Task<IActionResult> Apply(JobApplication model)
        {

            model.Id = Guid.NewGuid();
            model.AppliedAt = DateTime.UtcNow;
            model.Status = JobApplicationStatus.Pending;

            await _jobApplicationRepository.Add(model);
            return RedirectToAction("IndexGuest", "JobPost");
        }
    }

}
