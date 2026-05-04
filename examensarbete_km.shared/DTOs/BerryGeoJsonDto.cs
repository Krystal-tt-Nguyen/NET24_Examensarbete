namespace examensarbete_km.shared.DTOs;

public class BerryGeoJsonDto
{
    public required int Id { get; set; }
    public required string GeoJson { get; set; }
    public required int BerryTypeId { get; set; }
    public required string Name { get; set; }
    public DateTime DateFound { get; set; }
}
