using System;
using System.Collections.Generic;
using System.Text;

namespace examensarbete_km.shared.DTOs;

public class BerryLocationDto
{
    public int Id { get; set; }
    public required string GeoJSON { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public int QuantityId { get; set; }
    public DateTime DateFound { get; set; }
    public required int UserId { get; set; }
    public required int BerryTypeId { get; set; }
}
