using System.ComponentModel.DataAnnotations;
using TouchlineFpl.Models;

namespace TouchlineFpl.DTOs;

public class TeamFormViewModel
{
    public int? Id { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
}

public class TeamDetailsViewModel
{
    public FantasyTeam Team { get; set; } = null!;
    public IReadOnlyList<Player> AvailablePlayers { get; set; } = [];
    public int MaxSquadSize { get; set; } = 15;
    public int MaxPlayersPerClub { get; set; } = 3;
    public decimal BudgetCap { get; set; } = 100.0m;
}