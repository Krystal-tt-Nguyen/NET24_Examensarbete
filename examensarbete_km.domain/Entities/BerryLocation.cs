using examensarbete_km.domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace examensarbete_km.domain.Entities;

public class BerryLocation 
{
    public int Id { get; set; }
    public required string GeoJSON { get; set; }

    public required string Name { get; set; }
    public string? Description { get; set; }

    public virtual int QuantityId { get; set; }
    [NotMapped]
    [EnumDataType(typeof(BerryQuantity))]
    public BerryQuantity Quantity
    {
        get { return (BerryQuantity)this.QuantityId; }
        set { this.QuantityId = (int)value; }
    }

    public DateTime DateFound { get; set; }


    // Foreign keys
    public required int UserId { get; set; } 
    public required int BerryTypeId { get; set; }


    // Navigation properites
    public User? User { get; set; } 
    public BerryType? BerryType { get; set; }
}
