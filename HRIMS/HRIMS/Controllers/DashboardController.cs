using BusinessObject.Enum;
using BusinessObject.Interfaces;
using HRIMS.Models;
using Microsoft.AspNetCore.Mvc;

namespace HRIMS.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly IPayrollRepository _payrollRepository;
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IAccountRepository _accountRepository;

        public DashboardController(
            ILeaveRequestRepository leaveRequestRepository,
            IPayrollRepository payrollRepository,
            IAttendanceRepository attendanceRepository,
            IDepartmentRepository departmentRepository,
            IAccountRepository employeeRepository)
        {
            _leaveRequestRepository = leaveRequestRepository;
            _payrollRepository = payrollRepository;
            _attendanceRepository = attendanceRepository;
            _departmentRepository = departmentRepository;
            _accountRepository = employeeRepository;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel
            {
                TotalEmployees = (await _accountRepository.GetAll()).Where(a => !a.IsDeleted).Count(),
                TotalDepartments = (await _departmentRepository.GetAll()).Where(a => !a.IsDeleted).Count(),
                PendingLeaveRequests = (await _leaveRequestRepository.GetAll()).Where(a => !a.IsDeleted).Count(lr => lr.Status == LeaveStatus.Pending),
                ProcessedPayrolls = (await _payrollRepository.GetAll()).Where(a => !a.IsDeleted).Count(),
                RecentAttendances = (await _attendanceRepository.GetAll()).Where(a => !a.IsDeleted)
                    .OrderByDescending(a => a.CheckIn)
                    .Take(5)
                    .ToList()
            };

            return View(model);
        }
    }

}
