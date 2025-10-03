namespace Samaritan.Api.Models;

public class Database
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string ServerName { get; set; } = null!;
    public string DatabaseName { get; set; } = null!;
    public string ConnectionString { get; set; } = null!;
    public int QaEnvironmentId { get; set; }
    public QaEnvironment QaEnvironment { get; set; } = null!;
}