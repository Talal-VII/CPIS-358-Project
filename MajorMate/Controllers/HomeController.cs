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

    public IActionResult Majors()
    {
        return View();
    }

    public IActionResult MajorDetails()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(string email, string pwd)
    {
        // TODO: check the User table here when the database is ready
        // for now we only have one test user
        if (email == "test@test.com" && pwd == "12345678")
        {
            SetSession("username", "Test User");
            SetSession("email", email);
            return RedirectToAction("Index");
        }

        ViewBag.Error = "Wrong email or password.";
        return View();
    }

    [HttpGet]
    public IActionResult Signup()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Signup(string fullname, string email, string pwd, string confirmPwd)
    {
        if (fullname == null || fullname.Trim() == "")
        {
            ViewBag.Error = "Please enter your name.";
        }
        else if (email == null)
        {
            ViewBag.Error = "Please enter your email.";
        }
        else if (pwd == null || pwd.Length < 8)
        {
            ViewBag.Error = "Password must be at least 8 characters.";
        }
        else if (pwd != confirmPwd)
        {
            ViewBag.Error = "Passwords do not match.";
        }
        else
        {
            // TODO: save to User table when the database is ready
            SetSession("username", fullname);
            SetSession("email", email);
            return RedirectToAction("Index");
        }

        return View();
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
