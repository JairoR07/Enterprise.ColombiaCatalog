namespace Enterprise.ColombiaCatalog.Entities;

public class Region
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime SyncedAtUtc { get; set; }

    public ICollection<Department> Departments { get; set; } = new List<Department>();
}