using BusinessObject.Entities;
using BusinessObject.Interfaces;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRIMS.Controllers
{
    public class JobPostController : Controller
    {
        private readonly IJobPostRepository _jobPostRepository;
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly IEmailSender _emailSender;

        public JobPostController(IJobPostRepository jobPostRepository, IJobApplicationRepository jobApplicationRepository, IEmailSender emailSender)
        {
            _jobPostRepository = jobPostRepository;
            _jobApplicationRepository = jobApplicationRepository;
            _emailSender = emailSender;
        }

        public async Task<IActionResult> Index()
        {
            var jobPosts = await _jobPostRepository.GetAll();
            return View(jobPosts);
        }

        public async Task<IActionResult> IndexGuest()
        {
            var jobPosts = await _jobPostRepository.GetAll();
            return View(jobPosts);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(JobPost model)
        {

            model.Id = Guid.NewGuid();
            model.CreatedAt = DateTime.UtcNow;
            model.CreatedById = Guid.Parse(HttpContext.Session.GetString("UserID"));

            await _jobPostRepository.Add(model);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Detail(Guid id)
        {
            var jobPost = await _jobPostRepository.GetById(id);
            if (jobPost == null)
            {
                return NotFound();
            }
            return View(jobPost);
        }

        public async Task<IActionResult> DetailGuest(Guid id)
        {
            var jobPost = await _jobPostRepository.GetById(id);
            if (jobPost == null)
            {
                return NotFound();
            }
            return View(jobPost);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(Guid applicationId)
        {
            var application = await _jobApplicationRepository.GetById(applicationId);
            if (application == null) return NotFound();

            application.Status = JobApplicationStatus.Accepted;
            await _jobApplicationRepository.Update(application);

            string content = $"Dear {application.FullName},\n\nCongratulations! Your application for {application.JobPost.Title} has been approved.";
            await _emailSender.SendEmailAsync(application.Email, "Job Application Approved", content);

            return RedirectToAction("Detail", new { id = application.JobPostId });
        }

        [HttpPost]
        public async Task<IActionResult> Reject(Guid applicationId)
        {
            var application = await _jobApplicationRepository.GetById(applicationId);
            if (application == null) return NotFound();

            application.Status = JobApplicationStatus.Rejected;
            await _jobApplicationRepository.Update(application);

            string content = $"Dear {application.FullName},\n\nWe regret to inform you that your application for {application.JobPost.Title} has been rejected.";
            await _emailSender.SendEmailAsync(application.Email, "Job Application Rejected", content);

            return RedirectToAction("Detail", new { id = application.JobPostId });
        }

        [HttpPost]
        public async Task<IActionResult> InviteForInterview(Guid applicationId, DateTime interviewDate)
        {
            var application = await _jobApplicationRepository.GetById(applicationId);
            if (application == null) return NotFound();

            application.Status = JobApplicationStatus.Interview;
            application.InterviewAt = interviewDate;
            await _jobApplicationRepository.Update(application);

            string content = $"Dear {application.FullName},\n\nYou are invited for an interview for {application.JobPost.Title} on {interviewDate:yyyy-MM-dd HH:mm}.";
            await _emailSender.SendEmailAsync(application.Email, "Interview Invitation", content);

            return RedirectToAction("Detail", new { id = application.JobPostId });
        }

        [HttpPost]
        public async Task<IActionResult> AddReview(Guid applicationId, string review)
        {
            var application = await _jobApplicationRepository.GetById(applicationId);
            if (application == null) return NotFound();

            application.Review = review;
            await _jobApplicationRepository.Update(application);

            return RedirectToAction("Detail", new { id = application.JobPostId });
        }

    }

}
