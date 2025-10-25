using Aplicacion.DTOs.User;
using AutoMapper;
using Dominio.Entities;

namespace Aplicacion.Mapping
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserResponseDTO>()
                .ForMember(dest => dest.Rol, opt => opt.MapFrom(src => src.Roles.FirstOrDefault().Role.Nombre))
                .ReverseMap();

            CreateMap<UserCreateDTO, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());
        }
    }
}
