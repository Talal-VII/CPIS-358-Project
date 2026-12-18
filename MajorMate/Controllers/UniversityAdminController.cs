using MajorMate.Models;
using Microsoft.AspNetCore.Mvc;

namespace MajorMate.Controllers;

[AutoValidateAntiforgeryToken]
public class UniversityAdminController(MajorMateDbContext db) : Controller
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
        ViewBag.Majors = db.Majors.ToList();
        ViewBag.Links = db.MajorUniversities.ToList();

        var universities = db.Universities.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            string word = q.Trim();
            universities = universities.Where(u => u.Name.Contains(word));
        }

        return View(universities.OrderBy(u => u.Name).ToList());
    }

    // add a new university (id = 0) or save the changes of an old one
    [HttpPost]
    public IActionResult Save(University form, int[] majorIds)
    {
        if (!IsAdmin())
            return RedirectToAction("Login", "Home");

        if (string.IsNullOrWhiteSpace(form.Name) || string.IsNullOrWhiteSpace(form.City))
        {
            TempData["Error"] = "Enter the university name and city.";
            return RedirectToAction(nameof(Index));
        }

        // the website can be empty, but if it is written it must be a real link
        string website = (form.Website ?? "").Trim();
        if (website != "" && !website.StartsWith("https://") && !website.StartsWith("http://"))
        {
            TempData["Error"] = "The website must start with https://";
            return RedirectToAction(nameof(Index));
        }

        var university = form.Id == 0 ? new University() : db.Universities.Find(form.Id);
        if (university == null)
            return NotFound();

        // an empty box comes as null, so we save "" instead
        university.Name = form.Name.Trim();
        university.City = form.City.Trim();
        university.Type = form.Type ?? "";
        university.Language = form.Language ?? "";
        university.Admission = form.Admission ?? "";
        university.Fees = form.Fees ?? "";
        university.Support = form.Support ?? "";
        university.JobResults = form.JobResults ?? "";
        university.Website = website;

        if (form.Id == 0)
            db.Universities.Add(university);

        db.SaveChanges();

        // save which majors this university offers
        var majors = db.Majors.ToList();
        foreach (var major in majors)
        {
            var link = db.MajorUniversities
                .FirstOrDefault(x => x.UniversityId == university.Id && x.MajorId == major.Id);
            bool isChecked = majorIds.Contains(major.Id);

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

        TempData["Message"] = university.Name + " was saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        if (!IsAdmin())
            return RedirectToAction("Login", "Home");

        var university = db.Universities.Find(id);
        if (university == null)
            return NotFound();

        db.Universities.Remove(university);
        db.SaveChanges();

        TempData["Message"] = university.Name + " was deleted.";
        return RedirectToAction(nameof(Index));
    }
}
