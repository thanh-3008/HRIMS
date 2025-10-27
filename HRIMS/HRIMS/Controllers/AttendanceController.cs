using BusinessObject.Entities;
using BusinessObject.Interfaces;
using HRIMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HRIMS.Controllers
{
    public class AttendanceController : Controller
    {
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public AttendanceController(IAttendanceRepository attendanceRepository, IEmployeeRepository employeeRepository)
        {
            _attendanceRepository = attendanceRepository;
            _employeeRepository = employeeRepository;
        }
        public async Task<IActionResult> Index(string searchTerm, DateTime? startDate, DateTime? endDate, int pageNumber = 1, int pageSize = 10)
        {
            var attendances = await _attendanceRepository.GetAll();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                attendances = attendances
                    .Where(a => a.Employee.User.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (startDate.HasValue)
            {
                attendances = attendances
                    .Where(a => a.CreatedAt.Date >= startDate.Value.Date)
                    .ToList();
            }

            if (endDate.HasValue)
            {
                attendances = attendances
                    .Where(a => a.CreatedAt.Date <= endDate.Value.Date)
                    .ToList();
            }

            ViewBag.SearchTerm = searchTerm;
            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

            int totalRecords = attendances.Count();
            var pagedAttendances = attendances.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.PageSize = pageSize;

            return View(pagedAttendances);
        }
        public async Task<IActionResult> MyAttendance(DateTime? startDate, DateTime? endDate, int pageNumber = 1, int pageSize = 10)
        {

            var userId = Guid.Parse(HttpContext.Session.GetString("UserID"));
            var attendances = await _attendanceRepository.GetAll();

            attendances = attendances.Where(a => a.Employee.UserID == userId).ToList();

            if (startDate.HasValue)
            {
                attendances = attendances
                    .Where(a => a.CreatedAt.Date >= startDate.Value.Date)
                    .ToList();
            }

            if (endDate.HasValue)
            {
                attendances = attendances
                    .Where(a => a.CreatedAt.Date <= endDate.Value.Date)
                    .ToList();
            }

            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

            int totalRecords = attendances.Count();
            var pagedAttendances = attendances.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.PageSize = pageSize;

            return View(pagedAttendances);
        }

        public async Task<IActionResult> Create()
        {
            var employees = await _employeeRepository.GetAll();
            ViewBag.Employees = employees.Select(e => new SelectListItem
            {
                Value = e.ID.ToString(),
                Text = e.User.FullName
            }).ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(AttendanceViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            await _attendanceRepository.Add(new Attendance
            {
                EmployeeID = model.EmployeeID,
                CheckIn = model.CheckIn,
                CheckOut = model.CheckOut,
                WorkHours = model.CheckOut.HasValue ? (decimal)(model.CheckOut.Value - model.CheckIn).TotalHours : 0
            });

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var attendance = await _attendanceRepository.GetById(id);
            if (attendance == null) return NotFound();

            var employees = await _employeeRepository.GetAll();
            ViewBag.Employees = employees.Select(e => new SelectListItem
            {
                Value = e.ID.ToString(),
                Text = e.User.FullName
            }).ToList();

            return View(new AttendanceViewModel
            {
                ID = attendance.ID,
                EmployeeID = attendance.EmployeeID,
                CheckIn = attendance.CheckIn,
                CheckOut = attendance.CheckOut
            });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(AttendanceViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var employees = await _employeeRepository.GetAll();
                ViewBag.Employees = employees.Select(e => new SelectListItem
                {
                    Value = e.ID.ToString(),
                    Text = e.User.FullName
                }).ToList();
                return View(model);
            }

            var existingAttendance = await _attendanceRepository.GetById(model.ID);
            if (existingAttendance == null) return NotFound();

            existingAttendance.EmployeeID = model.EmployeeID;
            existingAttendance.CheckIn = model.CheckIn;
            existingAttendance.CheckOut = model.CheckOut;
            existingAttendance.WorkHours = model.CheckOut.HasValue ? (decimal)(model.CheckOut.Value - model.CheckIn).TotalHours : 0;
            existingAttendance.UpdatedAt = DateTime.UtcNow;

            await _attendanceRepository.Update(existingAttendance);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            var attendance = await _attendanceRepository.GetById(id);
            if (attendance == null) return NotFound();
            attendance.IsDeleted = true;

            await _attendanceRepository.Update(attendance);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ReportAttendance(Guid id, string reportNote)
        {
            var existingAttendance = await _attendanceRepository.GetById(id);
            if (existingAttendance == null) return NotFound();

            existingAttendance.Note = reportNote;
            existingAttendance.IsReported = true;

            await _attendanceRepository.Update(existingAttendance);
            return RedirectToAction(nameof(MyAttendance));
        }

    }
}
