namespace EC.Application.Features.Categories.DTOs;


public class CreateCategoryRequestDto
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}
