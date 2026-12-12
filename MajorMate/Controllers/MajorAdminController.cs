using MajorMate.Models;
using Microsoft.AspNetCore.Mvc;

namespace MajorMate.Controllers;

[AutoValidateAntiforgeryToken]
public class MajorAdminController(MajorMateDbContext db) : Controller
{
    public IActionResult Index(string? q)
    {
        ViewBag.Query = q;
        var majors = db.Majors.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            majors = majors.Where(m => m.Name.Contains(q.Trim()));

        return View(majors.OrderBy(m => m.Name).ToList());
    }

    [HttpPost]
    public IActionResult Save(int id, string? name, string? description)
    {
        if (HttpContext.Session.GetString("email") == null)
            return RedirectToAction("Login", "Home");

        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["Error"] = "Enter a major name.";
            return RedirectToAction(nameof(Index));
        }

        var major = id == 0 ? new Major() : db.Majors.Find(id);
        if (major == null)
            return NotFound();

        major.Name = name.Trim();
        major.Description = description?.Trim() ?? "";
        if (id == 0)
            db.Majors.Add(major);

        db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        if (HttpContext.Session.GetString("email") == null)
            return RedirectToAction("Login", "Home");

        var major = db.Majors.Find(id);
        if (major == null)
            return NotFound();

        db.Majors.Remove(major);
        db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
}
