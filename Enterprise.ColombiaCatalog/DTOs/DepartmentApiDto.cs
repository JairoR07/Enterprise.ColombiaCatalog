namespace Enterprise.ColombiaCatalog.Models;

public class DepartmentApiDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }

    public int? CityCapitalId { get; set; }
    public int? Municipalities { get; set; }

    public int? Surface { get; set; }
    public int? Population { get; set; }

    public string? PhonePrefix { get; set; }

    public int? CountryId { get; set; }

    public int RegionId { get; set; }

    // Propiedades adicionales para datos relacionados (opcional)
    public object? CityCapital { get; set; }
    public object? Country { get; set; }
    public object? Cities { get; set; }
    public object? Region { get; set; }
    public object? NaturalAreas { get; set; }
    public object? Maps { get; set; }
    public object? IndigenousReservations { get; set; }
    public object? Airports { get; set; }
}