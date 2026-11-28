using CampusDesk.Data;
using CampusDesk.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;

namespace CampusDesk.Controllers;

public sealed class StudentsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? q)
    {
        var query = db.Students.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(s =>
                s.FirstName.Contains(q) ||
                s.LastName.Contains(q) ||
                s.AdmissionNumber.Contains(q) ||
                (s.Email != null && s.Email.Contains(q)));
        }

        ViewData["Query"] = q;
        ViewData["TotalStudents"] = await db.Students.CountAsync();
        ViewData["Courses"] = await db.Students.Select(s => s.Course).Distinct().CountAsync();
        ViewData["RecentStudents"] = await db.Students.CountAsync(s => s.CreatedAtUtc >= DateTime.UtcNow.AddDays(-30));

        var students = await query.OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ToListAsync();
        return View(students);
    }

    public IActionResult Create() => View(new Student());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Student student)
    {
        if (await db.Students.AnyAsync(s => s.AdmissionNumber == student.AdmissionNumber))
            ModelState.AddModelError(nameof(student.AdmissionNumber), "That admission number is already in use.");

        if (!ModelState.IsValid) return View(student);

        student.CreatedAtUtc = DateTime.UtcNow;
        db.Students.Add(student);
        try
        {
            await db.SaveChangesAsync();
            TempData["Success"] = "Student added successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException)
        {
            ModelState.AddModelError(nameof(student.AdmissionNumber), "Could not save the record. Check that the admission number is unique.");
            return View(student);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var student = await db.Students.FindAsync(id);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Student input)
    {
        if (id != input.Id) return BadRequest();

        if (await db.Students.AnyAsync(s => s.Id != id && s.AdmissionNumber == input.AdmissionNumber))
            ModelState.AddModelError(nameof(input.AdmissionNumber), "That admission number is already in use.");

        if (!ModelState.IsValid) return View(input);

        var student = await db.Students.FindAsync(id);
        if (student is null) return NotFound();

        student.AdmissionNumber = input.AdmissionNumber;
        student.FirstName = input.FirstName;
        student.LastName = input.LastName;
        student.Email = input.Email;
        student.Phone = input.Phone;
        student.Course = input.Course;
        student.Semester = input.Semester;
        student.DateOfBirth = input.DateOfBirth;

        try
        {
            await db.SaveChangesAsync();
            TempData["Success"] = "Student details updated.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(input.AdmissionNumber), "Could not update the record. Check that the admission number is unique.");
            return View(input);
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        var student = await db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        return student is null ? NotFound() : View(student);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var student = await db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var student = await db.Students.FindAsync(id);
        if (student is null) return NotFound();

        db.Students.Remove(student);
        await db.SaveChangesAsync();
        TempData["Success"] = "Student record deleted.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ExportCsv()
    {
        var students = await db.Students.AsNoTracking().OrderBy(s => s.LastName).ToListAsync();
        static string Csv(string? value) => "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
        var lines = new List<string> { "AdmissionNumber,FirstName,LastName,Email,Phone,Course,Semester" };
        lines.AddRange(students.Select(s => string.Join(",", new[]
        {
            Csv(s.AdmissionNumber), Csv(s.FirstName), Csv(s.LastName), Csv(s.Email),
            Csv(s.Phone), Csv(s.Course), s.Semester.ToString()
        })));
        return File(System.Text.Encoding.UTF8.GetBytes(string.Join(Environment.NewLine, lines)),
            "text/csv", "campusdesk-students.csv");
    }
}
