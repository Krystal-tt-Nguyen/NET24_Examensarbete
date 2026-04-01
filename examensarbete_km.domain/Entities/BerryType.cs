namespace examensarbete_km.domain.Entities;

public class BerryType
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? ColorCode { get; set; }

    public List<BerryLocation> Locations { get; set; } = [];
}
