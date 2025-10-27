using BusinessObject.Entities;
using BusinessObject.Interfaces;
using DataAccess.Repositories;
using HRIMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRIMS.Controllers
{
    public class LeaveRequestController : Controller
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly IRepository<Employee> _employeeRepository;
        private readonly IAccountRepository _accountRepository;

        public LeaveRequestController(ILeaveRequestRepository leaveRequestRepository, IRepository<Employee> employeeRepository, IAccountRepository accountRepository)
        {
            _leaveRequestRepository = leaveRequestRepository;
            _employeeRepository = employeeRepository;
            _accountRepository = accountRepository;
        }
        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, int pageNumber = 1, int pageSize = 10)
        {
            var leaveRequests = await _leaveRequestRepository.GetAll();

            if (startDate.HasValue)
            {
                leaveRequests = leaveRequests.Where(lr => lr.StartDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                leaveRequests = leaveRequests.Where(lr => lr.EndDate <= endDate.Value);
            }

            int totalRecords = leaveRequests.Count();
            var leaveRequestsPaged = leaveRequests
                .OrderBy(lr => lr.StartDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.CurrentPage = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

            return View(leaveRequestsPaged);
        }

        public async Task<IActionResult> EmployeeRequests(int pageNumber = 1, int pageSize = 5)
        {
            var userIdString = HttpContext.Session.GetString("UserID");
            var leaveRequests = await _leaveRequestRepository.GetLeaveRequestsByUserID(new Guid(userIdString));

            int totalRecords = leaveRequests.Count();
            var leaveRequestsPaged = leaveRequests
                .OrderByDescending(lr => lr.StartDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.CurrentPage = pageNumber;
            ViewBag.PageSize = pageSize;

            return View(leaveRequestsPaged);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(LeaveRequestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Employees = await _employeeRepository.GetAll();
                return View(model);
            }
            var userIdString = HttpContext.Session.GetString("UserID");
            var user = await _accountRepository.GetById(new Guid(userIdString));
            if (user == null) return NotFound();

            await _leaveRequestRepository.Add(new LeaveRequest
            {
                ID = Guid.NewGuid(),
                EmployeeID = user.Employee.ID,
                LeaveType = model.LeaveType,
                EndDate = model.EndDate,
                StartDate = model.StartDate,
                Reason = model.Reason
            });
            return RedirectToAction("EmployeeRequests");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var leaveRequest = await _leaveRequestRepository.GetById(id);
            if (leaveRequest == null || leaveRequest.Status != BusinessObject.Enum.LeaveStatus.Pending)
            {
                return NotFound();
            }

            return View(leaveRequest);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Guid id, LeaveRequest model)
        {
            var leaveRequest = await _leaveRequestRepository.GetById(id);
            if (leaveRequest == null || leaveRequest.Status != BusinessObject.Enum.LeaveStatus.Pending)
            {
                return NotFound();
            }

            leaveRequest.LeaveType = model.LeaveType;
            leaveRequest.StartDate = model.StartDate;
            leaveRequest.EndDate = model.EndDate;
            leaveRequest.Reason = model.Reason;
            leaveRequest.UpdatedAt = DateTime.UtcNow;

            await _leaveRequestRepository.Update(leaveRequest);
            return RedirectToAction("EmployeeRequests");
        }

        [HttpGet]
        public async Task<IActionResult> HR(Guid id)
        {
            var leaveRequest = await _leaveRequestRepository.GetById(id);
            if (leaveRequest == null || leaveRequest.Status != BusinessObject.Enum.LeaveStatus.Pending)
            {
                return NotFound();
            }

            return View(leaveRequest);
        }

        [HttpPost]
        public async Task<IActionResult> HR(Guid id, LeaveRequest model)
        {
            var leaveRequest = await _leaveRequestRepository.GetById(id);
            if (leaveRequest == null || leaveRequest.Status != BusinessObject.Enum.LeaveStatus.Pending)
            {
                return NotFound();
            }

            leaveRequest.LeaveType = model.LeaveType;
            leaveRequest.StartDate = model.StartDate;
            leaveRequest.EndDate = model.EndDate;
            leaveRequest.Reason = model.Reason;
            leaveRequest.UpdatedAt = DateTime.UtcNow;

            await _leaveRequestRepository.Update(leaveRequest);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Approve(Guid id)
        {
            var leaveRequest = await _leaveRequestRepository.GetById(id);
            if (leaveRequest == null) return NotFound();

            leaveRequest.Status = BusinessObject.Enum.LeaveStatus.Accepted;
            await _leaveRequestRepository.Update(leaveRequest);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Reject(Guid id)
        {
            var leaveRequest = await _leaveRequestRepository.GetById(id);
            if (leaveRequest == null) return NotFound();

            leaveRequest.Status = BusinessObject.Enum.LeaveStatus.Rejected;
            await _leaveRequestRepository.Update(leaveRequest);

            return RedirectToAction("Index");
        }
    }

}
