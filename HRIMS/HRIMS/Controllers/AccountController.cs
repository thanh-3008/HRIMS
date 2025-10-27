using BusinessObject.Entities;
using BusinessObject.Enum;
using BusinessObject.Interfaces;
using HRIMS.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.UI.Services;
using BusinessObject.Util;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace HRIMS.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IRepository<Employee> _employeeRepository;
        private readonly IEmailSender _emailSender;

        public AccountController(IAccountRepository accountRepository, IDepartmentRepository departmentRepository, IRepository<Employee> employeeRepository, IEmailSender emailSender)
        {
            _accountRepository = accountRepository;
            _departmentRepository = departmentRepository;
            _employeeRepository = employeeRepository;
            _emailSender = emailSender;
        }

        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _accountRepository.Authenticate(model.Email, model.Password);
            if (user != null)
            {
                // Lưu thông tin user vào session
                HttpContext.Session.SetString("UserID", user.ID.ToString());
                HttpContext.Session.SetString("UserEmail", user.Email);
                HttpContext.Session.SetString("UserRole", user.Role.ToString());

                return RedirectToAction("Index", "Dashboard");
            }

            ModelState.AddModelError("", "Invalid login attempt.");
            return View(model);
        }
        
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            var user = await _accountRepository.GetUserByEmail(model.Email);
            if (user == null) return NotFound();

            string password = PasswordGenerator.GenerateRandomPassword();

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
            await _accountRepository.Update(user);

            string content = "New password: " + password;
            await _emailSender.SendEmailAsync(model.Email, "Reset Password", content);
            return RedirectToAction("Login", "Account");
        }
        
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var userIdString = HttpContext.Session.GetString("UserID");
            if (string.IsNullOrEmpty(userIdString))
            {
                TempData["ErrorMessage"] = "You must be logged in to change password.";
                return RedirectToAction("Login");
            }

            var userId = Guid.Parse(userIdString);
            var success = await _accountRepository.UpdatePassword(userId, model.OldPassword, model.NewPassword);

            if (success)
            {
                TempData["SuccessMessage"] = "Password changed successfully.";
                return RedirectToAction("ChangePassword");
            }
            else
            {
                TempData["ErrorMessage"] = "Old password is incorrect.";
                return View(model);
            }
        }
        public async Task<IActionResult> Index(string searchTerm, int pageNumber = 1, int pageSize = 10)
        {
            var users = await _accountRepository.GetAll();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                users = users.Where(u => u.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            int totalRecords = users.Count();
            var usersPaged = users
                .OrderBy(u => u.FullName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.CurrentPage = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.SearchTerm = searchTerm;

            return View(usersPaged);
        }


        public async Task<IActionResult> Details(Guid id)
        {
            var user = await _accountRepository.GetById(id);
            if (user == null) return NotFound();

            var model = new UserViewModel
            {
                ID = user.ID,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                DepartmentName = user.Employee?.Department?.Name ?? "N/A",
                JobTitle = user.Employee?.JobTitle ?? "N/A",
                EmploymentStatus = user.Employee?.EmploymentStatus ?? EmploymentStatus.Active
            };

            return View(model);
        }

        public async Task<IActionResult> Profile(Guid id)
        {
            var user = await _accountRepository.GetById(id);
            if (user == null) return NotFound();

            var model = new UserViewModel
            {
                ID = user.ID,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                DepartmentName = user.Employee?.Department?.Name ?? "N/A",
                JobTitle = user.Employee?.JobTitle ?? "N/A",
                EmploymentStatus = user.Employee?.EmploymentStatus ?? EmploymentStatus.Active
            };

            return View(model);
        }

        public async Task<IActionResult> Register()
        {
            var departments = await _departmentRepository.GetAll();
            ViewBag.Departments = departments.Select(d => new SelectListItem
            {
                Value = d.ID.ToString(),
                Text = d.Name
            }).ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var departments = await _departmentRepository.GetAll();
                ViewBag.Departments = departments.Select(d => new SelectListItem
                {
                    Value = d.ID.ToString(),
                    Text = d.Name
                }).ToList();
                return View(model);
            }

            var user = new User
            {
                ID = Guid.NewGuid(),
                FullName = model.FullName,
                Email = model.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Role = model.Role,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            var employee = new Employee
            {
                ID = Guid.NewGuid(),
                UserID = user.ID,
                DepartmentID = model.DepartmentID,
                JobTitle = model.JobTitle,
                EmploymentStatus = model.EmploymentStatus,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _accountRepository.Register(user, employee);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var user = await _accountRepository.GetById(id);
            if (user == null) return NotFound();

            var departments = await _departmentRepository.GetAll();
            ViewBag.Departments = departments.Select(d => new SelectListItem
            {
                Value = d.ID.ToString(),
                Text = d.Name
            }).ToList();

            return View(new EditViewModel
            {
                ID = user.ID,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                DepartmentID = user.Employee?.DepartmentID ?? Guid.Empty,
                JobTitle = user.Employee?.JobTitle ?? "N/A",
                EmploymentStatus = user.Employee?.EmploymentStatus ?? EmploymentStatus.Active
            });
        }


        [HttpPost]
        public async Task<IActionResult> Edit(Guid id, EditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var departments = await _departmentRepository.GetAll();
                ViewBag.Departments = departments.Select(d => new SelectListItem
                {
                    Value = d.ID.ToString(),
                    Text = d.Name
                }).ToList();
                return View(model);
            }

            var user = await _accountRepository.GetById(id);
            if (user == null) return NotFound();

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.Role = model.Role;
            user.UpdatedAt = DateTime.UtcNow;

            await _accountRepository.Update(user);

            var employee = await _employeeRepository.GetById(user.Employee.ID);
            if (employee != null)
            {
                employee.DepartmentID = model.DepartmentID;
                employee.JobTitle = model.JobTitle;
                employee.EmploymentStatus = model.EmploymentStatus;
                employee.UpdatedAt = DateTime.UtcNow;

                await _employeeRepository.Update(employee);
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            var user = await _accountRepository.GetById(id);

            user.IsDeleted = true;

            await _accountRepository.Update(user);

            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }

    }
}
