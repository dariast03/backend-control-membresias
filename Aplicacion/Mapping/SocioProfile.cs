using Aplicacion.DTOs.Socio;
using AutoMapper;
using Dominio.Entities;

namespace Aplicacion.Mapping
{
    public class SocioProfile : Profile
    {
        public SocioProfile()
        {
            CreateMap<Socio, SocioResponseDTO>()
                .ForMember(dest => dest.NombreCompleto, opt => opt.MapFrom(src => src.Usuario.Nombres))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Usuario.Email));
            CreateMap<SocioCreateDTO, Socio>();
        }
    }
}
