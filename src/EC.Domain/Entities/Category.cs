using EC.Domain.Common;

namespace EC.Domain.Entities;

public class Category : BaseEntity
{
    public int CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }
}
