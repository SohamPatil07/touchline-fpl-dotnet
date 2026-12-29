using Microsoft.EntityFrameworkCore;
using TouchlineFpl.Data;
using TouchlineFpl.Models;

namespace TouchlineFpl.Repositories;

// Temporary clean repository for PageController until feature/teams merges
public class FantasyTeamRepository
{
    private readonly AppDbContext _db;

    public FantasyTeamRepository(AppDbContext db)
    {
        _db = db;
    }

    public List<FantasyTeam> GetAll()
    {
        return _db.FantasyTeams
            .AsNoTracking()
            .ToList();
    }

    public FantasyTeam? GetByUserIdWithPicksAndPlayers(long userId)
    {
        return _db.FantasyTeams
            .Include(t => t.Picks)
            .ThenInclude(tp => tp.Player)
            .FirstOrDefault(t => t.UserId == userId);
    }

    public void Delete(FantasyTeam team)
    {
        _db.FantasyTeams.Remove(team);
        _db.SaveChanges();
    }
}
