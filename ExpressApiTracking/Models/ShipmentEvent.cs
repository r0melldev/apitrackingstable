using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpressApiTracking.Models;

[Table("shipment_event")]
public class ShipmentEvent : BaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public long Id { get; set; }

    [Column("shipment_id")]
    public long ShipmentId { get; set; }

    [StringLength(20)]
    [Column("shipment_tracking_number")]
    public string ShipmentTrackingNumber { get; set; } = string.Empty;

    [StringLength(70)]
    [Column("last_checkpoint")]
    public string LastCheckpoint { get; set; } = string.Empty;

    [Column("service_response")]
    public string? ServiceResponse { get; set; } = null;
}