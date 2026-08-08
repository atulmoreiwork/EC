using EC.Domain.Common;

namespace EC.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public int RefreshTokenId { get; set; }

    public int UserId { get; set; }

    public string Token { get; set; } = string.Empty;

    public DateTime ExpiryDate { get; set; }

    public bool IsRevoked { get; set; }

    // Navigation Property
    public User User { get; set; } = null!;
}
