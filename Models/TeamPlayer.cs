using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TouchlineFpl.Models;

[Table("team_players")]
public class TeamPlayer
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("team_id")]
    public long TeamId { get; set; }

    [ForeignKey(nameof(TeamId))]
    public FantasyTeam? Team { get; set; }

    [Column("player_id")]
    public long PlayerId { get; set; }

    [ForeignKey(nameof(PlayerId))]
    public Player? Player { get; set; }
}
