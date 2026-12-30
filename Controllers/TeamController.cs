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
    public async Task<IActionResult> Index()
    {
        var userId = GetUserId();
        if (userId is null) return Challenge();

        var teams = await teamService.GetUserTeamsAsync(userId.Value);
        return View(teams);
    }

    public IActionResult Create() => View("Form", new TeamFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TeamFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View("Form", model);

        var userId = GetUserId();
        if (userId is null) return Challenge();

        var team = await teamService.CreateTeamAsync(userId.Value, model.Name);
        return RedirectToAction(nameof(Details), new { id = team.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var userId = GetUserId();
        if (userId is null) return Challenge();

        var team = await teamService.GetOwnedTeamAsync(id, userId.Value);
        if (team is null) return NotFound();

        return View("Form", new TeamFormViewModel { Id = team.Id, Name = team.Name });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TeamFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View("Form", model);

        var userId = GetUserId();
        if (userId is null) return Challenge();

        var updated = await teamService.RenameTeamAsync(id, userId.Value, model.Name);
        if (!updated) return NotFound();

        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var userId = GetUserId();
        if (userId is null) return Challenge();

        var team = await teamService.GetOwnedTeamAsync(id, userId.Value);
        if (team is null) return NotFound();

        var players = await db.Players
            .AsNoTracking()
            .OrderBy(p => p.Position)
            .ThenBy(p => p.Name)
            .ToListAsync();

        return View(new TeamDetailsViewModel
        {
            Team = team,
            AvailablePlayers = players
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddPlayer(int teamId, int playerId)
    {
        var userId = GetUserId();
        if (userId is null) return Challenge();

        var (ok, error) = await teamService.AddPlayerAsync(teamId, userId.Value, playerId);
        TempData[ok ? "Success" : "Error"] = ok ? "Player added." : error;
        return RedirectToAction(nameof(Details), new { id = teamId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemovePlayer(int teamId, int playerId)
    {
        var userId = GetUserId();
        if (userId is null) return Challenge();

        var (ok, error) = await teamService.RemovePlayerAsync(teamId, userId.Value, playerId);
        TempData[ok ? "Success" : "Error"] = ok ? "Player removed." : error;
        return RedirectToAction(nameof(Details), new { id = teamId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetCaptain(int teamId, int playerId, bool viceCaptain = false)
    {
        var userId = GetUserId();
        if (userId is null) return Challenge();

        var (ok, error) = await teamService.SetCaptainAsync(teamId, userId.Value, playerId, viceCaptain);
        TempData[ok ? "Success" : "Error"] = ok
            ? (viceCaptain ? "Vice-captain updated." : "Captain updated.")
            : error;
        return RedirectToAction(nameof(Details), new { id = teamId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();
        if (userId is null) return Challenge();

        var deleted = await teamService.DeleteTeamAsync(id, userId.Value);
        if (!deleted) return NotFound();

        TempData["Success"] = "Team deleted.";
        return RedirectToAction(nameof(Index));
    }

    private int? GetUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return int.TryParse(raw, out var id) ? id : null;
    }
}