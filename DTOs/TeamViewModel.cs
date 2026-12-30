using System.ComponentModel.DataAnnotations;
using TouchlineFpl.Models;

namespace TouchlineFpl.DTOs;

public class TeamFormViewModel
{
    public long? Id { get; set; }

    [Required(ErrorMessage = "Team name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Team name must be between 2 and 100 characters.")]
    public string Name { get; set; } = string.Empty;

    public List<long> PlayerIds { get; set; } = new();
}

public class TeamDetailsViewModel
{
    public FantasyTeam Team { get; set; } = null!;
    public IReadOnlyList<Player> AvailablePlayers { get; set; } = [];
    public int MaxSquadSize { get; set; } = 15;
    public int MaxPlayersPerClub { get; set; } = 3;
    public decimal BudgetCap { get; set; } = 80.0m;
}
