using AR_MANGEMENT.Models;
using Microsoft.AspNetCore.Mvc;

namespace AR_MANGEMENT.Controllers
{
    public class HomeController : Controller
    {
        private readonly EmployeeDbContext _context;

        // Constructor injection of DbContext
        public HomeController(EmployeeDbContext context)
        {
            _context = context;
        }

        // Default action: show all employees
        public IActionResult Index()
        {
            var employees = _context.Employees.ToList();
            return View(employees);
        }

        // Show details of a single employee
        public IActionResult Details(int id)
        {
            var employee = _context.Employees.FirstOrDefault(e => e.EmpId == id);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }

        // Create new employee (GET)
        public IActionResult Create()
        {
            return View();
        }

        // Create new employee (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Add(employee);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(employee);
        }
    }
}
