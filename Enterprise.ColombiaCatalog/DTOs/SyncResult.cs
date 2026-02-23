namespace Enterprise.ColombiaCatalog.DTOs;

public class SyncResult
{
    public int Inserted { get; set; }
    public int Updated { get; set; }
    public int Skipped { get; set; }
    public int TotalFromApi { get; set; }
}