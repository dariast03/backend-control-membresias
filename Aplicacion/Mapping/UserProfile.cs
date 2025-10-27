using Aplicacion.DTOs.User;
using AutoMapper;
using Dominio.Entities;
using System.Linq;

namespace Aplicacion.Mapping
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            // 🔹 De User → UserResponseDTO
            CreateMap<User, UserResponseDTO>()
                .ForMember(dest => dest.Rol, opt => opt.MapFrom(src =>
                    src.Roles != null && src.Roles.Any()
                        ? src.Roles.FirstOrDefault().Role.Nombre
                        : "Usuario" // Valor por defecto si aún no tiene rol
                ))
                .ReverseMap();

            // 🔹 De UserCreateDTO → User
            CreateMap<UserCreateDTO, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());
        }
    }
}
