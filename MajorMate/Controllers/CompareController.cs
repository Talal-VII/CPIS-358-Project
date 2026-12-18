using MajorMate.Models;
using Microsoft.AspNetCore.Mvc;

namespace MajorMate.Controllers;

public class CompareController(MajorMateDbContext db) : Controller
{
    // type is "majors", "universities" or "programs"
    // a program is one major at one university, like CS at KAU
    public IActionResult Index(string? type, int[] ids)
    {
        // used to fill the checkboxes
        ViewBag.Majors = db.Majors.ToList();
        ViewBag.Universities = db.Universities.ToList();
        ViewBag.Programs = db.MajorUniversities.ToList();
        ViewBag.Type = type ?? "majors";
        ViewBag.Ids = ids;

        // the user just opened the page
        if (type == null)
        {
            return View();
        }

        ids = ids.Distinct().ToArray();
        if (ids.Length < 2 || ids.Length > 3)
        {
            ViewBag.Error = "Please choose 2 or 3 to compare.";
            return View();
        }

        CompareTable table;
        if (type == "universities")
        {
            table = CompareUniversities(ids);
        }
        else if (type == "programs")
        {
            table = ComparePrograms(ids);
        }
        else
        {
            table = CompareMajors(ids);
        }

        // happens if an id in the link does not exist
        if (table.Names.Count < 2)
        {
            ViewBag.Error = "Please choose 2 or 3 to compare.";
            return View();
        }

        return View(table);
    }

    private CompareTable CompareMajors(int[] ids)
    {
        CompareTable table = new CompareTable();
        CompareRow years = AddRow(table, "Years");
        CompareRow subjects = AddRow(table, "Main courses");
        CompareRow needed = AddRow(table, "Skills you need");
        CompareRow gained = AddRow(table, "Skills you'll gain");
        CompareRow careers = AddRow(table, "Jobs");
        CompareRow rate = AddRow(table, "Employment rate");
        CompareRow salary = AddRow(table, "Average pay");
        CompareRow offered = AddRow(table, "Offered at");

        for (int i = 0; i < ids.Length; i++)
        {
            int id = ids[i];
            var major = db.Majors.Find(id);
            if (major == null)
            {
                continue;
            }

            var universities = db.MajorUniversities
                .Where(x => x.MajorId == id)
                .Select(x => x.University!.Name)
                .ToList();

            table.Names.Add(major.Name);
            years.Values.Add(major.Years);
            subjects.Values.Add(major.Subjects);
            needed.Values.Add(major.SkillsNeeded);
            gained.Values.Add(major.SkillsGained);
            careers.Values.Add(major.Careers);
            rate.Values.Add(major.EmploymentRate);
            salary.Values.Add(major.AverageSalary);
            offered.Values.Add(string.Join("\n", universities));
        }

        return table;
    }

    private CompareTable CompareUniversities(int[] ids)
    {
        CompareTable table = new CompareTable();
        CompareRow city = AddRow(table, "City");
        CompareRow kind = AddRow(table, "Public or private");
        CompareRow language = AddRow(table, "Language of study");
        CompareRow offered = AddRow(table, "Majors offered");
        CompareRow admission = AddRow(table, "Admission requirements");
        CompareRow fees = AddRow(table, "Fees");
        CompareRow support = AddRow(table, "Support");
        CompareRow jobs = AddRow(table, "Job results");

        for (int i = 0; i < ids.Length; i++)
        {
            int id = ids[i];
            var university = db.Universities.Find(id);
            if (university == null)
            {
                continue;
            }

            var majors = db.MajorUniversities
                .Where(x => x.UniversityId == id)
                .Select(x => x.Major!.Name)
                .ToList();

            table.Names.Add(university.Name);
            city.Values.Add(university.City);
            kind.Values.Add(university.Type);
            language.Values.Add(university.Language);
            offered.Values.Add(string.Join("\n", majors));
            admission.Values.Add(university.Admission);
            fees.Values.Add(university.Fees);
            support.Values.Add(university.Support);
            jobs.Values.Add(university.JobResults);
        }

        return table;
    }

    private CompareTable ComparePrograms(int[] ids)
    {
        CompareTable table = new CompareTable();
        CompareRow years = AddRow(table, "Years");
        CompareRow language = AddRow(table, "Language of study");
        CompareRow admission = AddRow(table, "Admission requirements");
        CompareRow fees = AddRow(table, "Fees");
        CompareRow skills = AddRow(table, "Skills you'll gain");
        CompareRow salary = AddRow(table, "Average pay (major)");
        CompareRow jobs = AddRow(table, "Job results (university)");

        for (int i = 0; i < ids.Length; i++)
        {
            var program = db.MajorUniversities.Find(ids[i]);
            if (program == null)
            {
                continue;
            }

            // a program always has a major and a university
            var major = db.Majors.Find(program.MajorId)!;
            var university = db.Universities.Find(program.UniversityId)!;

            table.Names.Add(major.Name + " at " + university.Name);
            years.Values.Add(major.Years);
            language.Values.Add(university.Language);
            admission.Values.Add(university.Admission);
            fees.Values.Add(university.Fees);
            skills.Values.Add(major.SkillsGained);
            salary.Values.Add(major.AverageSalary);
            jobs.Values.Add(university.JobResults);
        }

        return table;
    }

    // add an empty row to the table
    private CompareRow AddRow(CompareTable table, string label)
    {
        CompareRow row = new CompareRow();
        row.Label = label;
        table.Rows.Add(row);
        return row;
    }
}
