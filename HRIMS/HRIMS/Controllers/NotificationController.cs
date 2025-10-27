using BusinessObject.Entities;
using BusinessObject.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HRIMS.Controllers
{
    public class NotificationController : Controller
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IAccountRepository _userRepository;

        public NotificationController(INotificationRepository notificationRepository, IAccountRepository userRepository)
        {
            _notificationRepository = notificationRepository;
            _userRepository = userRepository;
        }

        public async Task<IActionResult> Index()
        {
            var notifications = await _notificationRepository.GetAll();
            return View(notifications.Where(n => !n.IsDeleted).OrderByDescending(n => n.Priotity).ThenByDescending(n => n.CreatedDate).ToList());
        }

        public async Task<IActionResult> Details(Guid id)
        {
            var notification = await _notificationRepository.GetById(id);
            if (notification == null || notification.IsDeleted) return NotFound();
            return View(notification);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Notification model)
        {

            var userId = Guid.Parse(HttpContext.Session.GetString("UserID"));

            model.Id = Guid.NewGuid();
            model.CreatedDate = DateTime.Now;
            model.CreatedById = userId;
            model.IsDeleted = false;

            await _notificationRepository.Add(model);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var notification = await _notificationRepository.GetById(id);
            if (notification == null || notification.IsDeleted) return NotFound();
            return View(notification);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Notification model)
        {

            var existingNotification = await _notificationRepository.GetById(model.Id);
            if (existingNotification == null || existingNotification.IsDeleted) return NotFound();

            existingNotification.Title = model.Title;
            existingNotification.Content = model.Content;
            existingNotification.Priotity = model.Priotity;

            await _notificationRepository.Update(existingNotification);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            var notification = await _notificationRepository.GetById(id);
            if (notification == null) return NotFound();

            notification.IsDeleted = true;
            await _notificationRepository.Update(notification);

            return RedirectToAction(nameof(Index));
        }
    }

}
