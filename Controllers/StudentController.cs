using Microsoft.AspNetCore.Mvc;
using StudentCourseRegistration.Models;

namespace StudentCourseRegistration.Controllers;

/// <summary>
/// Handles the Student pages: list, registration form and details.
/// Data lives in a static in-memory list (no database, as the
/// activity allows). ModelState.IsValid enforces the Data
/// Annotations on Student before anything is saved.
/// </summary>
public class StudentController : Controller
{
    private static readonly List<Student> Students = new()
    {
        new Student { Id = 1, Name = "Hamid Hussain",
            Email = "hamidhussain.129238@marwadiuniversity.ac.in",
            Course = ".NET Technologies", Semester = 5 },
        new Student { Id = 2, Name = "Aarav Patel",
            Email = "aarav.patel@example.com",
            Course = "Data Structures", Semester = 5 },
        new Student { Id = 3, Name = "Meera Shah",
            Email = "meera.shah@example.com",
            Course = "Cloud Computing", Semester = 5 },
    };

    // GET: /Student
    public IActionResult Index() => View(Students);

    // GET: /Student/Create
    public IActionResult Create() => View();

    // POST: /Student/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Student student)
    {
        if (!ModelState.IsValid)
        {
            // Invalid data: show the same form again with error messages.
            return View(student);
        }

        student.Id = Students.Count == 0 ? 1 : Students.Max(s => s.Id) + 1;
        Students.Add(student);
        return RedirectToAction(nameof(Index));
    }

    // GET: /Student/Details/1
    public IActionResult Details(int id)
    {
        var student = Students.FirstOrDefault(s => s.Id == id);
        if (student == null)
        {
            return NotFound();
        }
        return View(student);
    }
}
