using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BusinessObject.Entities;
using DataAccess.Repositories;
using BusinessObject.Interfaces;
using Microsoft.AspNetCore.Mvc.Rendering;
using HRIMS.Models;

namespace HRIMS.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IAccountRepository _accountRepository;

        public DepartmentController(IDepartmentRepository departmentRepository, IAccountRepository accountRepository)
        {
            _departmentRepository = departmentRepository;
            _accountRepository = accountRepository;
        }

        public async Task<IActionResult> MyDepartment()
        {
            var userId = Guid.Parse(HttpContext.Session.GetString("UserID"));
            var department = await _departmentRepository.GetMyDepartmentAsync(userId);

            if (department == null)
            {
                return NotFound("You are not assigned to any department.");
            }

            return View(department);
        }
        public async Task<IActionResult> Index(string searchTerm, int pageNumber = 1, int pageSize = 10)
        {
            var departments = await _departmentRepository.GetAll();

            // Lọc theo tên phòng ban nếu có searchTerm
            if (!string.IsNullOrEmpty(searchTerm))
            {
                departments = departments.Where(d => d.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            int totalRecords = departments.Count();
            var departmentsPaged = departments
                .OrderBy(d => d.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.CurrentPage = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.SearchTerm = searchTerm;

            return View(departmentsPaged);
        }

        public async Task<IActionResult> Details(Guid id)
        {
            var department = await _departmentRepository.GetById(id);
            if (department == null) return NotFound();
            return View(department);
        }

        public async Task<IActionResult> Create()
        {
            var managers = await _accountRepository.GetAll();
            ViewBag.Managers = managers.Select(d => new SelectListItem
            {
                Value = d.ID.ToString(),
                Text = d.FullName
            }).ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(DepartmentViewModel department)
        {
            if (!ModelState.IsValid) return View(department);

            await _departmentRepository.Add(new Department
            {
                ManagerID = department.ManagerID,
                Name = department.Name
            });
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var department = await _departmentRepository.GetById(id);
            if (department == null) return NotFound();
            var managers = await _accountRepository.GetAll();
            ViewBag.Managers = managers.Select(d => new SelectListItem
            {
                Value = d.ID.ToString(),
                Text = d.FullName
            }).ToList();
            return View(new DepartmentViewModel
            {
                ID = department.ID,
                Name = department.Name,
                ManagerID = department.ManagerID
            });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(DepartmentViewModel department)
        {
            if (!ModelState.IsValid) return View(department);

            var existingDepartment = await _departmentRepository.GetById(department.ID ?? Guid.Empty);
            if (existingDepartment == null) return NotFound();

            existingDepartment.Name = department.Name;
            existingDepartment.ManagerID = department.ManagerID;
            existingDepartment.UpdatedAt = DateTime.UtcNow;

            await _departmentRepository.Update(existingDepartment);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            var department = await _departmentRepository.GetById(id);
            if (department == null) return NotFound();
            department.IsDeleted = true;

            await _departmentRepository.Update(department);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _departmentRepository.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
