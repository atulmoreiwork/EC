using AutoMapper;
using EC.Application.Features.Categories.DTOs;
using EC.Domain.Entities;

namespace EC.Application.Features.Categories.Mapping;

public class CategoryProfile : Profile
{
    public CategoryProfile()
    {
        CreateMap<Category, CategoryResponseDto>();

        CreateMap<CreateCategoryRequestDto, Category>();

        CreateMap<UpdateCategoryRequestDto, Category>();
    }
}
