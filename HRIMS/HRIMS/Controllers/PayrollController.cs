using BusinessObject.Entities;
using BusinessObject.Interfaces;
using HRIMS.Models;
using Microsoft.AspNetCore.Mvc;

namespace HRIMS.Controllers
{
    public class PayrollController : Controller
    {
        private readonly IPayrollRepository _payrollRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IContractRepository _contractRepository;

        public PayrollController(
            IPayrollRepository payrollRepository,
            IEmployeeRepository employeeRepository,
            IContractRepository contractRepository)
        {
            _payrollRepository = payrollRepository;
            _employeeRepository = employeeRepository;
            _contractRepository = contractRepository;
        }

        [HttpPost]
        public async Task<IActionResult> Approve(Guid id)
        {
            var payroll = await _payrollRepository.GetById(id);
            if (payroll == null) return NotFound();

            payroll.IsApproved = true;
            payroll.UpdatedAt = DateTime.UtcNow;

            await _payrollRepository.Update(payroll);

            return RedirectToAction(nameof(ApproveList));
        }

        public async Task<IActionResult> ApproveList(int pageNumber = 1, int pageSize = 10)
        {
            var payrolls = await _payrollRepository.GetAll();
            payrolls = payrolls.Where(p => !p.IsDeleted && !p.IsApproved).ToList(); // Chỉ lấy payroll chưa duyệt

            int totalRecords = payrolls.Count();
            var pagedPayrolls = payrolls.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.PageSize = pageSize;

            return View(pagedPayrolls);
        }


        public async Task<IActionResult> Index(string searchTerm, Guid? employeeId, int pageNumber = 1, int pageSize = 10)
        {
            var payrolls = await _payrollRepository.GetAll();

            payrolls = payrolls.Where(p => !p.IsDeleted && p.IsApproved).ToList();

            if (employeeId.HasValue)
            {
                payrolls = payrolls.Where(p => p.EmployeeID == employeeId.Value).ToList();
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                payrolls = payrolls.Where(p => p.Employee.User.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                                   .ToList();
            }

            int totalRecords = payrolls.Count();
            var pagedPayrolls = payrolls.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.Employees = await _employeeRepository.GetAll();
            ViewBag.SearchTerm = searchTerm;
            ViewBag.EmployeeId = employeeId;
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.PageSize = pageSize;

            return View(pagedPayrolls);
        }

        public async Task<IActionResult> MyPayroll(int pageNumber = 1, int pageSize = 10)
        {
            var userId = Guid.Parse(HttpContext.Session.GetString("UserID"));
            var payrolls = await _payrollRepository.GetAll();

            payrolls = payrolls.Where(p => p.Employee.UserID == userId && !p.IsDeleted && p.IsApproved).ToList();

            int totalRecords = payrolls.Count();
            var pagedPayrolls = payrolls.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.Employees = await _employeeRepository.GetAll();
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.PageSize = pageSize;

            return View(pagedPayrolls);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Employees = await _employeeRepository.GetAll();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(PayrollViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Employees = await _employeeRepository.GetAll();
                return View(model);
            }

            var latestContract = (await _contractRepository.GetAll())
                .Where(c => c.EmployeeID == model.EmployeeID && !c.IsDeleted)
                .OrderByDescending(c => c.StartDate)
                .FirstOrDefault();

            if (latestContract == null)
            {
                ModelState.AddModelError("", "No valid contract found for the selected employee.");
                ViewBag.Employees = await _employeeRepository.GetAll();
                return View(model);
            }

            model.BasicSalary = latestContract.Salary;
            model.NetSalary = model.BasicSalary + model.Bonus - model.Deductions;

            var payroll = new Payroll
            {
                ID = Guid.NewGuid(),
                EmployeeID = model.EmployeeID,
                BasicSalary = model.BasicSalary,
                Bonus = model.Bonus,
                Deductions = model.Deductions,
                NetSalary = model.NetSalary,
                PaymentDate = model.PaymentDate,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _payrollRepository.Add(payroll);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var payroll = await _payrollRepository.GetById(id);
            if (payroll == null) return NotFound();

            var model = new PayrollViewModel
            {
                ID = payroll.ID,
                EmployeeID = payroll.EmployeeID,
                BasicSalary = payroll.BasicSalary,
                Bonus = payroll.Bonus,
                Deductions = payroll.Deductions,
                NetSalary = payroll.NetSalary,
                PaymentDate = payroll.PaymentDate
            };

            ViewBag.Employees = await _employeeRepository.GetAll();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(PayrollViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Employees = await _employeeRepository.GetAll();
                return View(model);
            }

            var existingPayroll = await _payrollRepository.GetById(model.ID ?? Guid.Empty);
            if (existingPayroll == null) return NotFound();

            existingPayroll.Bonus = model.Bonus;
            existingPayroll.Deductions = model.Deductions;
            existingPayroll.NetSalary = existingPayroll.BasicSalary + model.Bonus - model.Deductions;
            existingPayroll.PaymentDate = model.PaymentDate;
            existingPayroll.UpdatedAt = DateTime.UtcNow;

            await _payrollRepository.Update(existingPayroll);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetLatestSalary(Guid employeeId)
        {
            var latestSalary = await _payrollRepository.GetLatestSalary(employeeId);

            if (latestSalary != null)
            {
                return Json(new { success = true, salary = latestSalary.Value });
            }

            return Json(new { success = false });
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            var payroll = await _payrollRepository.GetById(id);
            if (payroll == null) return NotFound();

            payroll.IsDeleted = true;
            await _payrollRepository.Update(payroll);
            return RedirectToAction(nameof(Index));
        }
    }

}
