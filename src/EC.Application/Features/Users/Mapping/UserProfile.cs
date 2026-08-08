using AutoMapper;
using EC.Application.Features.Users.DTOs;
using EC.Domain.Entities;

namespace EC.Application.Features.Users.Mapping;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, UserListResponseDto>()
            .ForMember(dest => dest.FullName,
                opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"))
            .ForMember(dest => dest.RoleName,
                opt => opt.MapFrom(src => src.Role.Name));

        CreateMap<User, UserDetailsResponseDto>()
            .ForMember(dest => dest.RoleName,
                opt => opt.MapFrom(src => src.Role.Name));

        CreateMap<CreateUserRequestDto, User>();

        CreateMap<UpdateUserRequestDto, User>();
    }
}
