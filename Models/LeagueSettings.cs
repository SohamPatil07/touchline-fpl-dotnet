using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TouchlineFpl.Models;

[Table("league_settings")]
public class LeagueSettings
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("id")]
    public long Id { get; set; } = 1L;

    [Range(20.0, 200.0)]
    [Column("budget", TypeName = "decimal(5,1)")]
    public decimal Budget { get; set; } = 80.0m;

    [Range(1, 8)]
    [Column("min_def")]
    public int MinDef { get; set; } = 3;

    [Range(1, 8)]
    [Column("max_def")]
    public int MaxDef { get; set; } = 5;

    [Range(1, 8)]
    [Column("min_mid")]
    public int MinMid { get; set; } = 2;

    [Range(1, 8)]
    [Column("max_mid")]
    public int MaxMid { get; set; } = 5;

    [Range(1, 8)]
    [Column("min_fwd")]
    public int MinFwd { get; set; } = 1;

    [Range(1, 8)]
    [Column("max_fwd")]
    public int MaxFwd { get; set; } = 3;

    [Range(1, 11)]
    [Column("max_per_club")]
    public int MaxPerClub { get; set; } = 3;
}
