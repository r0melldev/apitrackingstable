using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpressApiTracking.Models;

[Table("configuration")]
public class Configuration : BaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public long Id { get; set; }

    [Required] 
    [Column("parameter")] 
    public string Parameter { get; set; } = string.Empty;

    [Required] 
    [Column("value")]
    public string Value { get; set; } = string.Empty;

    [Column("regex")]
    public string? Regex { get; set; }
}