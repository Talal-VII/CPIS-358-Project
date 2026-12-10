using Microsoft.AspNetCore.Mvc;

namespace MajorMate.Controllers;

public class AccountController : Controller
{
    public IActionResult Index()
    {
        ViewBag.sessionUserName = HttpContext.Session.GetString("username");
        ViewBag.sessionEmail = HttpContext.Session.GetString("email");
        return View();
    }
}
