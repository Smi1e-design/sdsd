using Maza.Domain.Common;

namespace Maza.Domain.Entities;

public sealed class City : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string NameRu { get; set; } = string.Empty;
    public string NameTg { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public ICollection<District> Districts { get; set; } = new List<District>();
}

public sealed class District : AuditableEntity
{
    public Guid CityId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string NameRu { get; set; } = string.Empty;
    public string NameTg { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public City City { get; set; } = null!;
}

public sealed class VenueCategory : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string NameRu { get; set; } = string.Empty;
    public string NameTg { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string? IconName { get; set; }
}

public sealed class Cuisine : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string NameRu { get; set; } = string.Empty;
    public string NameTg { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
}

public sealed class Feature : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string NameRu { get; set; } = string.Empty;
    public string NameTg { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;
}

public sealed class Dish : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string NameRu { get; set; } = string.Empty;
    public string NameTg { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string SearchKeywords { get; set; } = string.Empty;
}

