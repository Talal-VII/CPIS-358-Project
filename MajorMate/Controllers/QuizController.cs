using Microsoft.AspNetCore.Mvc;
using MajorMate.Models;

namespace MajorMate.Controllers;

public class QuizController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(string q1, string q2, string q3, string q4, string q5, string q6,
        [FromServices] MajorMateDbContext db)
    {
        string[] answers = { q1, q2, q3, q4, q5, q6 };

        // check that every question has an answer
        string missing = "";
        for (int i = 0; i < answers.Length; i++)
        {
            if (answers[i] == null)
            {
                if (missing != "")
                {
                    missing = missing + ", ";
                }
                missing = missing + (i + 1);
            }
        }

        if (missing != "")
        {
            ViewBag.Error = "Please answer all the questions. You missed question: " + missing;
            return View();
        }

        // every answer gives 1 point to one major
        int csPoints = 0;
        int itPoints = 0;
        int isPoints = 0;

        for (int i = 0; i < answers.Length; i++)
        {
            if (answers[i] == "cs")
            {
                csPoints = csPoints + 1;
            }
            else if (answers[i] == "it")
            {
                itPoints = itPoints + 1;
            }
            else if (answers[i] == "is")
            {
                isPoints = isPoints + 1;
            }
        }

        List<QuizResult> results = new List<QuizResult>();

        QuizResult cs = new QuizResult();
        cs.Name = "Computer Science";
        cs.Points = csPoints;
        cs.Reason = "You like computers, math and solving hard problems, so Computer Science fits you.";
        results.Add(cs);

        QuizResult it = new QuizResult();
        it.Name = "Information Technology";
        it.Points = itPoints;
        it.Reason = "You like working with devices and networks and fixing real problems, so Information Technology fits you.";
        results.Add(it);

        QuizResult infoSys = new QuizResult();
        infoSys.Name = "Information Systems";
        infoSys.Points = isPoints;
        infoSys.Reason = "You like technology but also people and business, so Information Systems fits you.";
        results.Add(infoSys);

        // find the id of every major, so we can link to its page
        for (int i = 0; i < results.Count; i++)
        {
            string name = results[i].Name;
            var major = db.Majors.FirstOrDefault(m => m.Name == name);
            if (major != null)
            {
                results[i].MajorId = major.Id;
            }
        }

        // match score in % (6 questions in total)
        for (int i = 0; i < results.Count; i++)
        {
            results[i].Percent = results[i].Points * 100 / answers.Length;
        }

        // sort the majors from the highest points to the lowest (bubble sort)
        for (int i = 0; i < results.Count - 1; i++)
        {
            for (int j = 0; j < results.Count - 1 - i; j++)
            {
                if (results[j].Points < results[j + 1].Points)
                {
                    QuizResult temp = results[j];
                    results[j] = results[j + 1];
                    results[j + 1] = temp;
                }
            }
        }

        // remember the top major in a cookie
        SetCookies("lastQuizResult", results[0].Name);

        return View("Result", results);
    }

    // delete the last quiz result
    public IActionResult Clear()
    {
        Response.Cookies.Delete("lastQuizResult");
        return RedirectToAction("Index", "Home");
    }

    // save a cookie in the user's browser
    // no Expires, so the cookie is deleted when the browser is closed
    private void SetCookies(string cookieName, string cookieValue)
    {
        CookieOptions options = new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.Strict
        };
        Response.Cookies.Append(cookieName, cookieValue, options);
    }
}
