using TouchlineFpl.Models;

namespace TouchlineFpl.DTOs;

public class UserTeamViewModel
{
    public User User { get; set; } = new();
    public FantasyTeam? Team { get; set; }
    public List<Player> Players { get; set; } = new();
    public decimal Budget { get; set; }
    public decimal TotalCost { get; set; }
    public decimal RemainingBudget { get; set; }
    public int TotalPoints { get; set; }
}
