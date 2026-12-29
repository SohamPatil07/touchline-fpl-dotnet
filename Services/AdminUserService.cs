using TouchlineFpl.Data;
using TouchlineFpl.DTOs;
using TouchlineFpl.Repositories;

namespace TouchlineFpl.Services;

public class AdminUserService
{
    private readonly UserRepository _userRepo;
    private readonly FantasyTeamRepository _teamRepo;
    private readonly LeagueSettingsService _settingsService;
    private readonly AppDbContext _db;

    public AdminUserService(
        UserRepository userRepo,
        FantasyTeamRepository teamRepo,
        LeagueSettingsService settingsService,
        AppDbContext db)
    {
        _userRepo = userRepo;
        _teamRepo = teamRepo;
        _settingsService = settingsService;
        _db = db;
    }

    public List<AdminUserViewModel> GetAllUsersWithTeams()
    {
        var users = _userRepo.GetAll();
        var teamNames = _teamRepo.GetAll()
            .ToDictionary(t => t.UserId, t => t.Name);

        return users.Select(u => new AdminUserViewModel
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            Role = u.Role,
            TeamName = teamNames.GetValueOrDefault(u.Id)
        }).ToList();
    }

    public UserTeamViewModel? GetUserTeamDetails(long userId)
    {
        var user = _userRepo.GetById(userId);
        if (user == null)
        {
            return null;
        }

        var team = _teamRepo.GetByUserIdWithPicksAndPlayers(user.Id);
        var players = team?.Picks
            .Where(tp => tp.Player != null)
            .Select(tp => tp.Player!)
            .OrderBy(p => p.Position)
            .ThenBy(p => p.Name)
            .ToList() ?? new();

        decimal totalCost = players.Sum(p => p.Price);
        decimal budget = _settingsService.Get().Budget;
        int totalPoints = players.Sum(p => p.TotalPoints);

        return new UserTeamViewModel
        {
            User = user,
            Team = team,
            Players = players,
            Budget = budget,
            TotalCost = totalCost,
            RemainingBudget = budget - totalCost,
            TotalPoints = totalPoints
        };
    }

    // Returns null if user does not exist; otherwise (Success, Message).
    public (bool Success, string Message)? DeleteUser(long userId, string? currentUserEmail, long? currentUserId)
    {
        var user = _userRepo.GetById(userId);
        if (user == null)
        {
            return null;
        }

        bool isSelf = (currentUserId.HasValue && user.Id == currentUserId.Value)
            || (!string.IsNullOrWhiteSpace(currentUserEmail)
                && string.Equals(user.Email, currentUserEmail, StringComparison.OrdinalIgnoreCase));

        if (isSelf)
        {
            return (false, "Cannot delete your own logged-in account.");
        }

        if (string.Equals(user.Role, "ADMIN", StringComparison.OrdinalIgnoreCase))
        {
            return (false, "Cannot delete an admin account.");
        }

        using var transaction = _db.Database.BeginTransaction();
        var team = _teamRepo.GetByUserIdWithPicksAndPlayers(user.Id);
        if (team != null)
        {
            _teamRepo.Delete(team);
        }

        _userRepo.Delete(user);
        transaction.Commit();

        return (true, $"User {user.Name} deleted.");
    }
}
