using BusinessObject.Entities;
using BusinessObject.Interfaces;
using DataAccess.Repositories;
using HRIMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HRIMS.Controllers
{
    public class ContractController : Controller
    {
        private readonly IContractRepository _contractRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public ContractController(IContractRepository contractRepository, IEmployeeRepository employeeRepository)
        {
            _contractRepository = contractRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<IActionResult> Index(string searchTerm, int pageNumber = 1, int pageSize = 10)
        {
            var contracts = await _contractRepository.GetAll();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                contracts = contracts.Where(c => c.Employee.User.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            int totalRecords = contracts.Count();
            var contractsPaged = contracts
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.CurrentPage = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.SearchTerm = searchTerm;

            return View(contractsPaged);
        }

        public async Task<IActionResult> Details(Guid id)
        {
            var contract = await _contractRepository.GetById(id);
            if (contract == null) return NotFound();
            return View(contract);
        }

        public async Task<IActionResult> MyContracts(string searchTerm, int pageNumber = 1, int pageSize = 10)
        {
            var userId = Guid.Parse(HttpContext.Session.GetString("UserID"));
            var contracts = await _contractRepository.GetAll();

            contracts = contracts.Where(c => c.Employee.UserID == userId).ToList();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                contracts = contracts.Where(c => c.Employee.User.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            int totalRecords = contracts.Count();
            var contractsPaged = contracts
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.CurrentPage = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.SearchTerm = searchTerm;

            return View(contractsPaged);
        }

        public async Task<IActionResult> MyContract(Guid id)
        {
            var contract = await _contractRepository.GetById(id);
            if (contract == null) return NotFound();
            return View(contract);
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
        public async Task<IActionResult> Create(ContractViewModel contract)
        {
            if (!ModelState.IsValid) return View(contract);

            await _contractRepository.Add(new Contract
            {
                EmployeeID = contract.EmployeeID,
                StartDate = contract.StartDate,
                EndDate = contract.EndDate,
                ContractType = contract.ContractType,
                SalaryTerms = contract.SalaryTerms,
                Salary = contract.Salary
            });
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var contract = await _contractRepository.GetById(id);
            if (contract == null) return NotFound();

            var employees = await _employeeRepository.GetAll();
            ViewBag.Employees = employees.Select(e => new SelectListItem
            {
                Value = e.ID.ToString(),
                Text = e.User.FullName
            }).ToList();

            return View(new ContractViewModel
            {
                ID = contract.ID,
                EmployeeID = contract.EmployeeID,
                StartDate = contract.StartDate,
                EndDate = contract.EndDate,
                ContractType = contract.ContractType,
                SalaryTerms = contract.SalaryTerms,
                Salary = contract.Salary
            });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ContractViewModel contract)
        {
            if (!ModelState.IsValid) return View(contract);

            var existingContract = await _contractRepository.GetById(contract.ID);
            if (existingContract == null) return NotFound();

            existingContract.EmployeeID = contract.EmployeeID;
            existingContract.StartDate = contract.StartDate;
            existingContract.EndDate = contract.EndDate;
            existingContract.ContractType = contract.ContractType;
            existingContract.SalaryTerms = contract.SalaryTerms;
            existingContract.UpdatedAt = DateTime.UtcNow;
            existingContract.Salary = contract.Salary;

            await _contractRepository.Update(existingContract);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            var contract = await _contractRepository.GetById(id);
            if (contract == null) return NotFound();
            contract.IsDeleted = true;

            await _contractRepository.Update(contract);
            return RedirectToAction(nameof(Index));
        }
    }

}
