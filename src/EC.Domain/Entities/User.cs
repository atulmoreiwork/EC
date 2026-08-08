using EC.Domain.Common;

namespace EC.Domain.Entities;

public class User : BaseEntity
{
    public int UserId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public int RoleId { get; set; }

    public string? ProfileImageUrl { get; set; }

    public bool EmailVerified { get; set; }

    public DateTime? LastLoginOn { get; set; }

    // Navigation Property
    public Role Role { get; set; } = null!;

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
