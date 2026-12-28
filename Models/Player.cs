using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TouchlineFpl.Models;

[Table("players")]
public class Player
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Required, MaxLength(100)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(60)]
    [Column("club")]
    public string Club { get; set; } = string.Empty;

    [Required]
    [Column("position", TypeName = "varchar(10)")]
    public Position Position { get; set; }

    [Range(4.0, 15.0)]
    [Column("price", TypeName = "decimal(4,1)")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    [Column("total_points")]
    public int TotalPoints { get; set; }

    [Column("available")]
    public bool Available { get; set; } = true;
}
