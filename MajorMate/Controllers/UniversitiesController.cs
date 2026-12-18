using MajorMate.Models;
using Microsoft.AspNetCore.Mvc;

namespace MajorMate.Controllers;

public class UniversitiesController(MajorMateDbContext db) : Controller
{
    // all universities
    public IActionResult Index()
    {
        return View(db.Universities.ToList());
    }

    // the page of one university
    public IActionResult Details(int id)
    {
        var university = db.Universities.Find(id);
        if (university == null)
        {
            return RedirectToAction("Index");
        }

        // the majors this university offers
        ViewBag.Majors = db.MajorUniversities
            .Where(x => x.UniversityId == id)
            .Select(x => x.Major!)
            .ToList();

        return View(university);
    }
}
