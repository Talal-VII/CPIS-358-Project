using MajorMate.Models;
using Microsoft.AspNetCore.Mvc;

namespace MajorMate.Controllers;

[AutoValidateAntiforgeryToken]
public class MajorAdminController(MajorMateDbContext db) : Controller
{
    // only the admin can use this page
    private bool IsAdmin()
    {
        return HttpContext.Session.GetString("isAdmin") == "yes";
    }

    public IActionResult Index(string? q)
    {
        if (!IsAdmin())
            return RedirectToAction("Login", "Home");

        ViewBag.Query = q;
        ViewBag.Universities = db.Universities.ToList();
        ViewBag.Links = db.MajorUniversities.ToList();

        var majors = db.Majors.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            string word = q.Trim();
            majors = majors.Where(m => m.Name.Contains(word));
        }

        return View(majors.OrderBy(m => m.Name).ToList());
    }

    // add a new major (id = 0) or save the changes of an old one
    [HttpPost]
    public IActionResult Save(Major form, int[] universityIds)
    {
        if (!IsAdmin())
            return RedirectToAction("Login", "Home");

        if (string.IsNullOrWhiteSpace(form.Name))
        {
            TempData["Error"] = "Enter a major name.";
            return RedirectToAction(nameof(Index));
        }

        var major = form.Id == 0 ? new Major() : db.Majors.Find(form.Id);
        if (major == null)
            return NotFound();

        // an empty box comes as null, so we save "" instead
        major.Name = form.Name.Trim();
        major.Code = form.Code ?? "";
        major.Description = form.Description ?? "";
        major.Overview = form.Overview ?? "";
        major.Years = form.Years ?? "";
        major.Subjects = form.Subjects ?? "";
        major.SkillsNeeded = form.SkillsNeeded ?? "";
        major.SkillsGained = form.SkillsGained ?? "";
        major.Careers = form.Careers ?? "";
        major.GoodFit = form.GoodFit ?? "";
        major.BadFit = form.BadFit ?? "";
        major.EmploymentRate = form.EmploymentRate ?? "";
        major.AverageSalary = form.AverageSalary ?? "";

        if (form.Id == 0)
            db.Majors.Add(major);

        db.SaveChanges();

        // save which universities offer this major
        var universities = db.Universities.ToList();
        foreach (var university in universities)
        {
            var link = db.MajorUniversities
                .FirstOrDefault(x => x.MajorId == major.Id && x.UniversityId == university.Id);
            bool isChecked = universityIds.Contains(university.Id);

            if (isChecked && link == null)
            {
                db.MajorUniversities.Add(new MajorUniversity { MajorId = major.Id, UniversityId = university.Id });
            }
            else if (!isChecked && link != null)
            {
                db.MajorUniversities.Remove(link);
            }
        }
        db.SaveChanges();

        TempData["Message"] = major.Name + " was saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        if (!IsAdmin())
            return RedirectToAction("Login", "Home");

        var major = db.Majors.Find(id);
        if (major == null)
            return NotFound();

        db.Majors.Remove(major);
        db.SaveChanges();

        TempData["Message"] = major.Name + " was deleted.";
        return RedirectToAction(nameof(Index));
    }
}
