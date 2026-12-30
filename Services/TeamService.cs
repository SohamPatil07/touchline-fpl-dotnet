using Microsoft.EntityFrameworkCore;
using TouchlineFpl.Data;
using TouchlineFpl.Models;

namespace TouchlineFpl.Services;

public class TeamService(AppDbContext db, LeagueSettingsService? settingsService = null)
{
    public async Task<List<FantasyTeam>> GetUserTeamsAsync(int userId)
    {
        return await db.FantasyTeams
            .AsNoTracking()
            .Include(t => t.TeamPlayers)
                .ThenInclude(tp => tp.Player)
            .Where(t => t.UserId == userId)
            .OrderBy(t => t.Name)
            .ToListAsync();
    }

    public async Task<FantasyTeam?> GetOwnedTeamAsync(int teamId, int userId, bool track = false)
    {
        var query = db.FantasyTeams
            .Include(t => t.TeamPlayers)
                .ThenInclude(tp => tp.Player)
            .Where(t => t.Id == teamId && t.UserId == userId);

        if (!track)
            query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync();
    }

    public async Task<FantasyTeam> CreateTeamAsync(int userId, string name)
    {
        var budget = await GetBudgetCapAsync();

        var team = new FantasyTeam
        {
            UserId = userId,
            Name = name.Trim(),
            BudgetRemaining = budget
        };

        db.FantasyTeams.Add(team);
        await db.SaveChangesAsync();
        return team;
    }

    public async Task<bool> RenameTeamAsync(int teamId, int userId, string name)
    {
        var team = await GetOwnedTeamAsync(teamId, userId, track: true);
        if (team is null) return false;

        team.Name = name.Trim();
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteTeamAsync(int teamId, int userId)
    {
        var team = await GetOwnedTeamAsync(teamId, userId, track: true);
        if (team is null) return false;

        db.FantasyTeams.Remove(team);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<(bool Ok, string? Error)> AddPlayerAsync(int teamId, int userId, int playerId)
    {
        var team = await GetOwnedTeamAsync(teamId, userId, track: true);
        if (team is null) return (false, "Team not found.");

        var player = await db.Players.FindAsync(playerId);
        if (player is null) return (false, "Player not found.");

        var maxSquadSize = await GetMaxSquadSizeAsync();
        var maxPerClub = await GetMaxPerClubAsync();

        if (team.TeamPlayers.Any(tp => tp.PlayerId == playerId))
            return (false, "Player is already in your squad.");

        if (team.TeamPlayers.Count >= maxSquadSize)
            return (false, $"Squad is full ({maxSquadSize} players max).");

        if (!string.IsNullOrWhiteSpace(player.Club))
        {
            var clubCount = team.TeamPlayers.Count(tp =>
                tp.Player != null && string.Equals(tp.Player.Club, player.Club, StringComparison.OrdinalIgnoreCase));
            if (clubCount >= maxPerClub)
                return (false, $"Maximum {maxPerClub} players allowed from {player.Club}.");
        }

        if (team.BudgetRemaining < player.Price)
            return (false, "Insufficient budget remaining.");

        team.BudgetRemaining -= player.Price;
        team.TeamPlayers.Add(new TeamPlayer
        {
            FantasyTeamId = team.Id,
            PlayerId = player.Id,
            IsStartingXi = team.TeamPlayers.Count < 11
        });

        await db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> RemovePlayerAsync(int teamId, int userId, int playerId)
    {
        var team = await GetOwnedTeamAsync(teamId, userId, track: true);
        if (team is null) return (false, "Team not found.");

        var entry = team.TeamPlayers.FirstOrDefault(tp => tp.PlayerId == playerId);
        if (entry is null) return (false, "Player is not in your squad.");

        var refund = entry.Player?.Price ?? 0m;
        team.BudgetRemaining += refund;
        team.TeamPlayers.Remove(entry);

        await db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> SetCaptainAsync(int teamId, int userId, int playerId, bool viceCaptain = false)
    {
        var team = await GetOwnedTeamAsync(teamId, userId, track: true);
        if (team is null) return (false, "Team not found.");

        var target = team.TeamPlayers.FirstOrDefault(tp => tp.PlayerId == playerId);
        if (target is null) return (false, "Player is not in your squad.");

        foreach (var tp in team.TeamPlayers)
        {
            if (viceCaptain) tp.IsViceCaptain = false;
            else tp.IsCaptain = false;
        }

        if (viceCaptain) target.IsViceCaptain = true;
        else target.IsCaptain = true;

        await db.SaveChangesAsync();
        return (true, null);
    }

    private async Task<decimal> GetBudgetCapAsync()
    {
        // Wire to LeagueSettingsService once you confirm its getter property name.
        _ = settingsService;
        return await Task.FromResult(100.0m);
    }

    private async Task<int> GetMaxSquadSizeAsync() => await Task.FromResult(15);
    private async Task<int> GetMaxPerClubAsync() => await Task.FromResult(3);
}