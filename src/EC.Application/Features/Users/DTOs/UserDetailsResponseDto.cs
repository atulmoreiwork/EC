namespace EC.Application.Features.Users.DTOs;

public class UserDetailsResponseDto
{
    public int UserId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public int RoleId { get; set; }

    public string RoleName { get; set; } = string.Empty;

    public string? ProfileImageUrl { get; set; }

    public bool EmailVerified { get; set; }

    public bool IsActive { get; set; }
}
