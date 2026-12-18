using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MajorMate.Models;

namespace MajorMate.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    // save a cookie in the user's browser for 15 days
    private void SetCookies(string cookieName, string cookieValue)
    {
        CookieOptions options = new CookieOptions
        {
            Expires = DateTime.Now.AddDays(15), // cookie expires in 15 days
            HttpOnly = true,                    // JavaScript can't read the cookie
            SameSite = SameSiteMode.Strict      // helps stop CSRF attacks
        };
        Response.Cookies.Append(cookieName, cookieValue, options);
    }

    // save a value in the session (on the server)
    private void SetSession(string key, string value)
    {
        HttpContext.Session.SetString(key, value);
    }

    public IActionResult Index()
    {
        string? username = HttpContext.Session.GetString("username");

        if (username != null)
        {
            // user is logged in, save their name
            SetCookies("userName", username);
        }
        else
        {
            // user is not logged in
            SetCookies("userName", "guest");
        }

        // save the browser type
        SetCookies("browserName", Request.Headers["User-Agent"].ToString());

        // used in the greeting on the Home page
        ViewBag.username = username;

        // the last quiz result (null if the user never did the quiz)
        ViewBag.lastQuizResult = Request.Cookies["lastQuizResult"];

        return View();
    }

    public IActionResult About()
    {
        return View();
    }

    // all majors, or only the ones that match the search
    public IActionResult Majors(string? q, [FromServices] MajorMateDbContext db)
    {
        ViewBag.Query = q;
        var majors = db.Majors.ToList();

        if (!string.IsNullOrWhiteSpace(q))
        {
            string word = q.Trim();
            majors = db.Majors.Where(m => m.Name.Contains(word) || m.Code.Contains(word)).ToList();
        }

        return View(majors);
    }

    // the page of one major
    public IActionResult MajorDetails(int id, [FromServices] MajorMateDbContext db)
    {
        var major = db.Majors.Find(id);
        if (major == null)
        {
            return RedirectToAction("Majors");
        }

        // the universities that offer this major
        ViewBag.Universities = db.MajorUniversities
            .Where(x => x.MajorId == id)
            .Select(x => x.University!)
            .ToList();

        return View(major);
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(string email, string pwd, [FromServices] MajorMateDbContext db)
    {
        var address = email?.Trim().ToLowerInvariant();
        var user = db.Users.FirstOrDefault(u => u.Email == address);
        var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<MajorMate.Models.User>();

        if (user == null || string.IsNullOrEmpty(pwd) ||
            hasher.VerifyHashedPassword(user, user.PasswordHash, pwd) ==
                Microsoft.AspNetCore.Identity.PasswordVerificationResult.Failed)
        {
            ViewBag.Error = "Wrong email or password.";
            return View();
        }

        HttpContext.Session.Clear(); // remove the old user first
        SetSession("username", user.Name);
        SetSession("email", user.Email);
        if (user.IsAdmin)
        {
            SetSession("isAdmin", "yes");
        }
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Signup()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Signup(string fullname, string email, string pwd, string confirmPwd,
        [FromServices] MajorMateDbContext db)
    {
        var address = email?.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(fullname) || string.IsNullOrWhiteSpace(address) ||
            string.IsNullOrEmpty(pwd) || pwd.Length < 8 || pwd != confirmPwd)
        {
            ViewBag.Error = "Enter your name and email, and use matching passwords of at least 8 characters.";
            return View();
        }

        if (db.Users.Any(u => u.Email == address))
        {
            ViewBag.Error = "This email is already registered.";
            return View();
        }

        var user = new MajorMate.Models.User { Name = fullname.Trim(), Email = address };
        var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<MajorMate.Models.User>();
        user.PasswordHash = hasher.HashPassword(user, pwd);
        db.Users.Add(user);
        db.SaveChanges();

        HttpContext.Session.Clear(); // remove the old user first
        SetSession("username", user.Name);
        SetSession("email", user.Email);
        return RedirectToAction("Index");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
