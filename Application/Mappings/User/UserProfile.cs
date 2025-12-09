using Application.DTOs.User;
using AutoMapper;
using Domain.Entities;

namespace Application.Mappings.User
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<UserDto, UserEntity>();
            CreateMap<UserEntity, ViewUserDto>();
        }
    }
}
