using Microsoft.AspNetCore.Mvc;
using TouchlineFpl.Models;
using TouchlineFpl.Services;

namespace TouchlineFpl.Controllers;

[ApiController]
[Route("api")]
public class ApiController : ControllerBase
{
    private readonly PlayerService _players;

    public ApiController(PlayerService players)
    {
        _players = players;
    }

    // 1. GET /api/players -> returns all players as JSON (200 OK)
    [HttpGet("players")]
    public IActionResult All()
    {
        var list = _players.Search("", "", null, "name");
        return Ok(list);
    }

    // 2. GET /api/players/5 -> returns 1 player as JSON (200 OK or 404 Not Found)
    [HttpGet("players/{id:long}")]
    public IActionResult One(long id)
    {
        try
        {
            return Ok(_players.Get(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { error = "Player not found." });
        }
    }

    // 3. POST /api/players -> creates a player from JSON (201 Created)
    [HttpPost("players")]
    public IActionResult Create([FromBody] Player p)
    {
        var saved = _players.Save(null, p);
        return CreatedAtAction(nameof(One), new { id = saved.Id }, saved);
    }

    // 4. PUT /api/players/5 -> updates an existing player from JSON (200 OK or 404)
    [HttpPut("players/{id:long}")]
    public IActionResult Update(long id, [FromBody] Player p)
    {
        try
        {
            return Ok(_players.Save(id, p));
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { error = "Player not found." });
        }
    }

    // 5. DELETE /api/players/5 -> deletes a player (204 No Content, 409 Conflict, or 404)
    [HttpDelete("players/{id:long}")]
    public IActionResult Delete(long id)
    {
        try
        {
            string? error = _players.Delete(id);
            if (error != null)
            {
                return Conflict(new { error });
            }
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { error = "Player not found." });
        }
    }

    // TODO: After Member 1 merges UserService & JwtService, add:
    // - [HttpPost("auth/login")] for JSON JWT login
    // - [Authorize] on GET endpoints and [Authorize(Roles = "ADMIN")] on POST/PUT/DELETE
}