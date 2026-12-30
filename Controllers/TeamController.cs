using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TouchlineFpl.Data;
using TouchlineFpl.DTOs;
using TouchlineFpl.Services;

namespace TouchlineFpl.Controllers;

[Authorize]
public class TeamController(TeamService teamService, AppDbContext db) : Controller
{
    [HttpGet("/team")]
    public async Task<IActionResult> Index()
    {
        var userId = GetUserId();
        if (userId is null) return Challenge();

        var team = await teamService.GetUserTeamAsync(userId.Value);
        ViewBag.Settings = teamService.GetSettings();
        return View(team);
    }

    [HttpGet("/team/new")]
    public async Task<IActionResult> Create()
    {
        var userId = GetUserId();
        if (userId is null) return Challenge();

        if (await teamService.GetUserTeamAsync(userId.Value) != null)
        {
            return RedirectToAction(nameof(Index));
        }

        await LoadFormDataAsync();
        return View("Form", new TeamFormViewModel());
    }

    [HttpGet("/team/edit")]
    public async Task<IActionResult> Edit()
    {
        var userId = GetUserId();
        if (userId is null) return Challenge();

        var team = await teamService.GetUserTeamAsync(userId.Value);
        if (team is null)
        {
            return RedirectToAction(nameof(Create));
        }

        await LoadFormDataAsync();
        return View("Form", new TeamFormViewModel
        {
            Id = team.Id,
            Name = team.Name,
            PlayerIds = team.Picks.Select(p => p.PlayerId).ToList()
        });
    }

    [HttpPost("/team/new")]
    [HttpPost("/team/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(TeamFormViewModel model)
    {
        var userId = GetUserId();
        if (userId is null) return Challenge();

        if (ModelState.IsValid)
        {
            var error = await teamService.SaveTeamAsync(userId.Value, model.Name, model.PlayerIds);
            if (error == null)
            {
                TempData["Success"] = "Team saved successfully!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Error = error;
        }

        await LoadFormDataAsync();
        return View("Form", model);
    }

    [HttpPost("/team/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete()
    {
        var userId = GetUserId();
        if (userId is null) return Challenge();

        await teamService.DeleteTeamAsync(userId.Value);
        TempData["Success"] = "Team deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadFormDataAsync()
    {
        ViewBag.Settings = teamService.GetSettings();
        ViewBag.Players = await db.Players
            .AsNoTracking()
            .Where(p => p.Available)
            .OrderBy(p => p.Position)
            .ThenBy(p => p.Name)
            .ToListAsync();
    }

    private long? GetUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return long.TryParse(raw, out var id) ? id : null;
    }
}
