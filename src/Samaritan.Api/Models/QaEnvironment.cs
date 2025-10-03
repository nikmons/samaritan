namespace Samaritan.Api.Models;

public class QaEnvironment
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public EnvironmentStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastUpdatedAt { get; set; }
    
    public List<Database> Databases { get; set; } = new();
    public List<SharedDirectory> SharedDirectories { get; set; } = new();
}

public enum EnvironmentStatus
{
    Available,
    InUse,
    Maintenance,
    Error
}