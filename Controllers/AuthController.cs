using Microsoft.AspNetCore.Mvc;
using TouchlineFpl.DTOs;
using TouchlineFpl.Services;

namespace TouchlineFpl.Controllers;

public class AuthController : Controller
{
    private readonly UserService _users;

    public AuthController(UserService users)
    {
        _users = users;
    }

    [HttpGet("/")]
    public IActionResult Home()
    {
        return View("~/Views/Home/Index.cshtml");
    }

    [HttpGet("/register")]
    public IActionResult RegisterPage()
    {
        return View("Register", new RegisterForm());
    }

    [HttpPost("/register")]
    public IActionResult Register(RegisterForm form)
    {
        if (!ModelState.IsValid)
        {
            return View("Register", form);
        }

        if (!_users.Register(form))
        {
            ModelState.AddModelError(nameof(form.Email), "Email is already registered.");
            return View("Register", form);
        }

        return Redirect("/login?registered=true");
    }

    [HttpGet("/login")]
    public IActionResult LoginPage()
    {
        return View("Login");
    }

    [HttpPost("/login")]
    public IActionResult Login(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return Redirect("/login?error=true");
        }

        var jwt = _users.Login(email, password);
        if (jwt == null)
        {
            return Redirect("/login?error=true");
        }

        Response.Cookies.Append("token", jwt, new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.Lax,
            Secure = Request.IsHttps,
            Path = "/",
            Expires = DateTimeOffset.UtcNow.AddMinutes(60)
        });

        return Redirect("/players");
    }

    [HttpPost("/logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("token", new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.Lax,
            Secure = Request.IsHttps,
            Path = "/"
        });

        return Redirect("/login?logout=true");
    }
}