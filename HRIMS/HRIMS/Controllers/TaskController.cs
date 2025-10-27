using BusinessObject.Entities;
using BusinessObject.Interfaces;
using HRIMS.Models;
using Microsoft.AspNetCore.Mvc;

namespace HRIMS.Controllers
{
    public class TaskController : Controller
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public TaskController(ITaskRepository taskRepository, IDepartmentRepository departmentRepository, IEmployeeRepository employeeRepository)
        {
            _taskRepository = taskRepository;
            _departmentRepository = departmentRepository;
            _employeeRepository = employeeRepository;
        }
        public async Task<IActionResult> Index(string searchTerm, Guid? departmentId, Guid? employeeId, int pageNumber = 1, int pageSize = 10)
        {
            var tasks = await _taskRepository.GetAll();

            if (departmentId.HasValue)
            {
                tasks = tasks.Where(t => t.DepartmentID == departmentId.Value).ToList();
            }

            if (employeeId.HasValue)
            {
                tasks = tasks.Where(t => t.AssignedTo == employeeId.Value).ToList();
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                tasks = tasks.Where(t => t.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                         t.Employee.User.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                             .ToList();
            }

            int totalRecords = tasks.Count();
            var pagedTasks = tasks.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.Departments = await _departmentRepository.GetAll();
            ViewBag.Employees = await _employeeRepository.GetAll();
            ViewBag.SearchTerm = searchTerm;
            ViewBag.DepartmentId = departmentId;
            ViewBag.EmployeeId = employeeId;
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.PageSize = pageSize;

            return View(pagedTasks);
        }
        
        public async Task<IActionResult> MyTask(string searchTerm, int pageNumber = 1, int pageSize = 10)
        {
            var userId = Guid.Parse(HttpContext.Session.GetString("UserID"));
            var tasks = await _taskRepository.GetAll();

            tasks = tasks.Where(t => t.Employee.UserID == userId).ToList();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                tasks = tasks.Where(t => t.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                         t.Employee.User.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                             .ToList();
            }

            int totalRecords = tasks.Count();
            var pagedTasks = tasks.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.Departments = await _departmentRepository.GetAll();
            ViewBag.Employees = await _employeeRepository.GetAll();
            ViewBag.SearchTerm = searchTerm;
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.PageSize = pageSize;

            return View(pagedTasks);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Departments = await _departmentRepository.GetAll();
            ViewBag.Employees = await _employeeRepository.GetAll();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(TaskViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = await _departmentRepository.GetAll();
                ViewBag.Employees = await _employeeRepository.GetAll();
                return View(model);
            }

            var task = new BusinessObject.Entities.Task
            {
                ID = Guid.NewGuid(),
                AssignedTo = model.AssignedTo,
                DepartmentID = model.DepartmentID,
                Title = model.Title,
                Description = model.Description,
                Status = model.Status,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _taskRepository.Add(task);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var task = await _taskRepository.GetById(id);
            if (task == null) return NotFound();

            var model = new TaskViewModel
            {
                ID = task.ID,
                AssignedTo = task.AssignedTo,
                DepartmentID = task.DepartmentID,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                StartDate = task.StartDate,
                EndDate = task.EndDate
            };

            ViewBag.Departments = await _departmentRepository.GetAll();
            ViewBag.Employees = await _employeeRepository.GetAll();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TaskViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = await _departmentRepository.GetAll();
                ViewBag.Employees = await _employeeRepository.GetAll();
                return View(model);
            }

            var existingTask = await _taskRepository.GetById(model.ID ?? Guid.Empty);
            if (existingTask == null) return NotFound();

            existingTask.AssignedTo = model.AssignedTo;
            existingTask.DepartmentID = model.DepartmentID;
            existingTask.Title = model.Title;
            existingTask.Description = model.Description;
            existingTask.Status = model.Status;
            existingTask.StartDate = model.StartDate;
            existingTask.EndDate = model.EndDate;
            existingTask.UpdatedAt = DateTime.UtcNow;

            await _taskRepository.Update(existingTask);
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Delete(Guid id)
        {
            var task = await _taskRepository.GetById(id);
            if (task == null) return NotFound();

            task.IsDeleted = true;
            await _taskRepository.Update(task);
            return RedirectToAction(nameof(Index));
        }
    }

}
