using EC.Domain.Common;

namespace EC.Domain.Entities;

public class Role : BaseEntity
{
    public int RoleId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    // Navigation Property
    public ICollection<User> Users { get; set; } = new List<User>();
}
