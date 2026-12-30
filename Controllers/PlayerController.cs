using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TouchlineFpl.Models;
using TouchlineFpl.Services;

namespace TouchlineFpl.Controllers;

[Authorize]
public class PlayerController : Controller
{
    private readonly PlayerService _service;

    public PlayerController(PlayerService service)
    {
        _service = service;
    }



    // 1. Show & filter all players: GET /players
    [HttpGet("/players")]
    public IActionResult Index(string q = "", string club = "", Position? position = null, string sort = "name")
    {
        var players = _service.Search(q, club, position, sort);

        ViewBag.Clubs = _service.GetClubs();
        ViewBag.Positions = Enum.GetValues<Position>();
        ViewBag.Q = q;
        ViewBag.Club = club;
        ViewBag.Position = position;
        ViewBag.Sort = sort;

        return View(players);
    }



    // 2. Show empty form to add a player: GET /admin/players/new
    [Authorize(Roles = "ADMIN")]
    [HttpGet("/admin/players/new")]
    public IActionResult Create()
    {
        return View("Form", new Player());
    }



    // 3. Show pre-filled form to edit a player: GET /admin/players/5/edit
    [Authorize(Roles = "ADMIN")]
    [HttpGet("/admin/players/{id:long}/edit")]
    public IActionResult Edit(long id)
    {
        var player = _service.Get(id);
        return View("Form", player);
    }



    // 4. Save new or edited player: POST /admin/players/new or /admin/players/5/edit
    [Authorize(Roles = "ADMIN")]
    [HttpPost("/admin/players/new")]
    [HttpPost("/admin/players/{id:long}/edit")]
    public IActionResult Save(long? id, Player player)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", player);
        }

        _service.Save(id, player);
        return RedirectToAction(nameof(Index));
    }



    // 5. Delete a player: POST /admin/players/5/delete
    [Authorize(Roles = "ADMIN")]
    [HttpPost("/admin/players/{id:long}/delete")]
    public IActionResult Delete(long id)
    {
        string? error = _service.Delete(id);
        if (error != null)
        {
            TempData["Error"] = error;
        }
        return RedirectToAction(nameof(Index));
    }
}