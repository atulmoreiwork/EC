namespace EC.Application.Features.Users.DTOs;

public class UpdateUserRequestDto
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public int RoleId { get; set; }

    public bool IsActive { get; set; }
}
