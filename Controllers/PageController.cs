using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TouchlineFpl.Models;
using TouchlineFpl.Services;

namespace TouchlineFpl.Controllers;

public class PageController : Controller
{
    private readonly LeagueSettingsService _settingsService;
    private readonly AdminUserService _adminUserService;

    public PageController(LeagueSettingsService settingsService, AdminUserService adminUserService)
    {
        _settingsService = settingsService;
        _adminUserService = adminUserService;
    }

    // GET /about
    [HttpGet("/about")]
    public IActionResult About()
    {
        var settings = _settingsService.Get();
        return View(settings);
    }

    // GET /admin/users
    // TODO: Add [Authorize(Roles = "ADMIN")] after AuthController is merged into main
    [HttpGet("/admin/users")]
    public IActionResult AdminUsers()
    {
        var users = _adminUserService.GetAllUsersWithTeams();
        return View("~/Views/Admin/Users.cshtml", users);
    }

    // GET /admin/users/{id}/team
    // TODO: Add [Authorize(Roles = "ADMIN")] after AuthController is merged into main
    [HttpGet("/admin/users/{id:long}/team")]
    public IActionResult UserTeam(long id)
    {
        var model = _adminUserService.GetUserTeamDetails(id);
        if (model == null)
        {
            return NotFound("User not found");
        }

        return View("~/Views/Admin/UserTeam.cshtml", model);
    }

    // POST /admin/users/{id}/delete
    // TODO: Add [Authorize(Roles = "ADMIN")] after AuthController is merged into main
    [HttpPost("/admin/users/{id:long}/delete")]
    public IActionResult DeleteUser(long id)
    {
        var currentUserEmail = User.FindFirstValue(ClaimTypes.Email)
            ?? User.FindFirstValue("email")
            ?? User.Identity?.Name;
        var rawUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? User.FindFirstValue("id");
        long? currentUserId = long.TryParse(rawUserId, out var parsedId) ? parsedId : null;

        var result = _adminUserService.DeleteUser(id, currentUserEmail, currentUserId);
        if (result == null)
        {
            return NotFound("User not found");
        }

        if (result.Value.Success)
        {
            TempData["Success"] = result.Value.Message;
        }
        else
        {
            TempData["Error"] = result.Value.Message;
        }

        return RedirectToAction(nameof(AdminUsers));
    }

    // GET /admin/settings
    // TODO: Add [Authorize(Roles = "ADMIN")] after AuthController is merged into main
    [HttpGet("/admin/settings")]
    public IActionResult Settings()
    {
        var settings = _settingsService.Get();
        return View("~/Views/Admin/Settings.cshtml", settings);
    }

    // POST /admin/settings
    // TODO: Add [Authorize(Roles = "ADMIN")] after AuthController is merged into main
    [HttpPost("/admin/settings")]
    public IActionResult SaveSettings(LeagueSettings settings)
    {
        if (ModelState.IsValid)
        {
            string? error = _settingsService.Save(settings);
            if (error == null)
            {
                return Redirect("/admin/settings?saved");
            }
            ViewBag.Error = error;
        }

        return View("~/Views/Admin/Settings.cshtml", settings);
    }
}
