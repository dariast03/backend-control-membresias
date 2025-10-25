using Aplicacion.DTOs.Role;
using AutoMapper;
using Dominio.Entities;
using System.Data;

namespace Aplicacion.Mapping
{
    public class RoleProfile : Profile
    {
        public RoleProfile()
        {
            CreateMap<Rol, RoleResponseDTO>();
        }
    }
}
