namespace Enterprise.ColombiaCatalog.Entities;

public class Department
{
    public int Id { get; set; }

    public int RegionId { get; set; } 
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int? CityCapitalId { get; set; }
    public int? Municipalities { get; set; }

    public int? Surface { get; set; }
    public int? Population { get; set; }

    public string? PhonePrefix { get; set; }

    public int? CountryId { get; set; }

    public DateTime SyncedAtUtc { get; set; }
    public Region? Region { get; set; }
}