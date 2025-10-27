using BusinessObject.Entities;
using BusinessObject.Interfaces;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace HRIMS.Controllers
{
    public class FeedBackController : Controller
    {
        private readonly IFeedbackRepository _feedBackRepository;

        public FeedBackController(IFeedbackRepository feedBackRepository)
        {
            _feedBackRepository = feedBackRepository;
        }

        public async Task<IActionResult> Index()
        {
            var feedbacks = await _feedBackRepository.GetAll();
            return View(feedbacks.Where(f => !f.IsDeleted && f.ParentId == null).OrderByDescending(f => f.CreatedDate).ToList());
        }

        public async Task<IActionResult> Details(Guid id)
        {
            var feedback = await _feedBackRepository.GetById(id);
            if (feedback == null || feedback.IsDeleted) return NotFound();

            return View(feedback);
        }

        [HttpPost]
        public async Task<IActionResult> Reply(Guid ParentId, string Title, string Content)
        {
            var userId = Guid.Parse(HttpContext.Session.GetString("UserID"));

            var parentFeedback = await _feedBackRepository.GetById(ParentId);
            if (parentFeedback == null || parentFeedback.IsDeleted) return NotFound();

            var newReply = new FeedBack
            {
                Id = Guid.NewGuid(),
                Title = "",
                Content = Content,
                CreatedDate = DateTime.Now,
                CreatedById = userId,
                ParentId = ParentId
            };

            await _feedBackRepository.Add(newReply);
            return RedirectToAction("Details", new { id = ParentId });
        }


        public IActionResult Create(Guid? parentId)
        {
            ViewBag.ParentId = parentId ?? Guid.Empty;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(FeedBack model)
        {

            var userId = Guid.Parse(HttpContext.Session.GetString("UserID"));

            model.Id = Guid.NewGuid();
            model.CreatedDate = DateTime.UtcNow;
            model.CreatedById = userId;
            model.ParentId = null;
            model.IsDeleted = false;

            await _feedBackRepository.Add(model);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var feedback = await _feedBackRepository.GetById(id);
            if (feedback == null || feedback.IsDeleted) return NotFound();
            return View(feedback);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(FeedBack model)
        {
            var existingFeedback = await _feedBackRepository.GetById(model.Id);
            if (existingFeedback == null || existingFeedback.IsDeleted) return NotFound();

            existingFeedback.Title = model.Title;
            existingFeedback.Content = model.Content;

            await _feedBackRepository.Update(existingFeedback);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            var feedback = await _feedBackRepository.GetById(id);
            if (feedback == null) return NotFound();

            feedback.IsDeleted = true;
            await _feedBackRepository.Update(feedback);

            return RedirectToAction(nameof(Index));
        }
    }

}
