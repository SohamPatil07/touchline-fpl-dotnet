using Microsoft.EntityFrameworkCore;
using TouchlineFpl.Data;
using TouchlineFpl.Models;

namespace TouchlineFpl.Repositories;

public class PlayerRepository
{
    private readonly AppDbContext _db;

    public PlayerRepository(AppDbContext db)
    {
        _db = db;
    }




    // 1. Search, filter, and sort players
    public List<Player> Search(string q, string club, Position? position, string sort)
    {
        var query = _db.Players.AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(p => p.Name.Contains(q) || p.Club.Contains(q));
        }

        if (!string.IsNullOrWhiteSpace(club))
        {
            query = query.Where(p => p.Club == club);
        }

        if (position.HasValue)
        {
            query = query.Where(p => p.Position == position.Value);
        }

        query = sort switch
        {
            "price" => query.OrderByDescending(p => p.Price),
            "points" => query.OrderByDescending(p => p.TotalPoints),
            _ => query.OrderBy(p => p.Name)
        };

        return query.ToList();
    }




    // 2. Get unique club names for the dropdown
    public List<string> GetClubs()
    {
        return _db.Players
            .Select(p => p.Club)
            .Distinct()
            .OrderBy(c => c)
            .ToList();
    }




    // 3. Find 1 player by ID
    public Player? GetById(long id)
    {
        return _db.Players.Find(id);
    }



    // 4. Add a new player or update an existing one
    public Player Save(Player player)
    {
        if (player.Id == 0)
            _db.Players.Add(player);
        else
            _db.Players.Update(player);

        _db.SaveChanges();
        return player;
    }



    // 5. Check if any user's fantasy team owns this player
    public bool IsInAnyTeam(long playerId)
    {
        return _db.TeamPlayers.Any(tp => tp.PlayerId == playerId);
    }



    // 6. Delete a player from the database
    public void Delete(Player player)
    {
        _db.Players.Remove(player);
        _db.SaveChanges();
    }
}