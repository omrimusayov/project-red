using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project_RED.Models;

namespace Project_RED.Controllers
{
    public class AssignmentsController : Controller
    {
        private readonly AppDbContext _context;

        public AssignmentsController(AppDbContext context)
        {
            _context = context;
        }

        private void PopulateStudentsDropDown(object? selectedStudent = null)
        {
            var students = _context.Students
                .OrderBy(s => s.LastName)
                .ThenBy(s => s.FirstName)
                .Select(s => new
                {
                    s.Id,
                    FullName = s.FirstName + " " + s.LastName
                })
                .ToList();

            ViewData["StudentId"] = new SelectList(students, "Id", "FullName", selectedStudent);
        }

        // GET: Assignments/Create
        [HttpGet]
        public IActionResult Create()
        {
            var model = new Assignment
            {
                DueDate = DateTime.Today
            };

            PopulateStudentsDropDown();
            return View(model);
        }

        // POST: Assignments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Assignment assignment)
        {
            if (ModelState.IsValid)
            {
                _context.Add(assignment);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Assignment added successfully!";
                return RedirectToAction(nameof(Index));
            }

            PopulateStudentsDropDown(assignment.StudentId);
            return View(assignment);
        }

        // GET: Assignments
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var assignments = await _context.Assignments
                .Include(a => a.Student)
                .OrderByDescending(a => a.Id)
                .ToListAsync();

            return View(assignments);
        }
    }
}