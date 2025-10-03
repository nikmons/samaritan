namespace Samaritan.Api.Models;

public class SharedDirectory
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Path { get; set; } = null!;
    public string? Description { get; set; }
    public int QaEnvironmentId { get; set; }
    public QaEnvironment QaEnvironment { get; set; } = null!;
}