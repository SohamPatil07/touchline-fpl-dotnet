using Microsoft.EntityFrameworkCore;
using TouchlineFpl.Data;
using TouchlineFpl.Models;

namespace TouchlineFpl.Services;

public class TeamService(AppDbContext db, LeagueSettingsService settingsService)
{
    public LeagueSettings GetSettings() => settingsService.Get();

    public async Task<FantasyTeam?> GetUserTeamAsync(long userId)
    {
        return await db.FantasyTeams
            .AsNoTracking()
            .Include(t => t.Picks)
                .ThenInclude(tp => tp.Player)
            .FirstOrDefaultAsync(t => t.UserId == userId);
    }

    public async Task<string?> SaveTeamAsync(long userId, string name, List<long>? rawPlayerIds)
    {
        var trimmedName = name.Trim();
        var ids = (rawPlayerIds ?? []).Distinct().ToList();

        // 1. Squad size: minimum 11, maximum 15
        if (ids.Count < 11)
            return $"Insufficient players: pick at least 11 players (you picked {ids.Count}).";
        if (ids.Count > 15)
            return $"Too many players: you can pick at most 15 players (you picked {ids.Count}).";

        // 2. Load players and verify availability
        var chosen = await db.Players
            .Where(p => ids.Contains(p.Id))
            .ToListAsync();

        if (chosen.Count != ids.Count)
            return "One or more selected players no longer exist.";

        if (chosen.Any(p => !p.Available))
            return "Remove unavailable players from your selection.";

        // 3. Formation minimums from LeagueSettings
        var s = settingsService.Get();
        var gk = chosen.Count(p => p.Position == Position.GK);
        var def = chosen.Count(p => p.Position == Position.DEF);
        var mid = chosen.Count(p => p.Position == Position.MID);
        var fwd = chosen.Count(p => p.Position == Position.FWD);

        if (gk < 1 || def < s.MinDef || mid < s.MinMid || fwd < s.MinFwd)
            return $"Formation minimum not met: pick at least 1 GK, {s.MinDef} DEF, {s.MinMid} MID, and {s.MinFwd} FWD.";

        // 4. Max players per club
        var overClub = chosen
            .GroupBy(p => p.Club, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(g => g.Count() > s.MaxPerClub);

        if (overClub != null)
            return $"At most {s.MaxPerClub} players allowed from {overClub.Key}.";

        // 5. Budget check
        var cost = chosen.Sum(p => p.Price);
        if (cost > s.Budget)
            return $"Over budget: £{cost:0.0}m exceeds the £{s.Budget:0.0}m limit.";

        // 6. Unique team name (excluding this user's own team)
        var nameTaken = await db.FantasyTeams
            .AnyAsync(t => t.Name == trimmedName && t.UserId != userId);
        if (nameTaken)
            return "That team name is already taken.";

        // 7. Create or update the user's single team
        var team = await db.FantasyTeams
            .Include(t => t.Picks)
            .FirstOrDefaultAsync(t => t.UserId == userId);

        if (team == null)
        {
            team = new FantasyTeam { UserId = userId };
            db.FantasyTeams.Add(team);
        }

        team.Name = trimmedName;
        team.Picks.Clear();
        foreach (var p in chosen)
        {
            team.Picks.Add(new TeamPlayer { PlayerId = p.Id });
        }

        await db.SaveChangesAsync();
        return null;
    }

    public async Task<bool> DeleteTeamAsync(long userId)
    {
        var team = await db.FantasyTeams.FirstOrDefaultAsync(t => t.UserId == userId);
        if (team is null) return false;

        db.FantasyTeams.Remove(team);
        await db.SaveChangesAsync();
        return true;
    }
}
