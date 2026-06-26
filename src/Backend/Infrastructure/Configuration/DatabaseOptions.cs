namespace Maza.Infrastructure.Configuration;

public sealed class DatabaseOptions
{
    public const string SectionName = "ConnectionStrings";

    public string PostgreSql { get; set; } = string.Empty;
    public string Redis { get; set; } = string.Empty;
    public string RabbitMq { get; set; } = string.Empty;
}

