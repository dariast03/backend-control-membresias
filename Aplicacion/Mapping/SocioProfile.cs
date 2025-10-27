using Aplicacion.DTOs.Socio;
using AutoMapper;
using Dominio.Entities;

namespace Aplicacion.Mapping
{
    public class SocioProfile : Profile
    {
        public SocioProfile()
        {
            // Socio → SocioResponseDTO
            CreateMap<Socio, SocioResponseDTO>()
                .ForMember(dest => dest.Nombres, opt => opt.MapFrom(src => src.Usuario.Nombres))
                .ForMember(dest => dest.Apellidos, opt => opt.MapFrom(src => src.Usuario.Apellidos))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Usuario != null ? src.Usuario.Email : null));

            // SocioCreateDTO → Socio
            CreateMap<SocioCreateDTO, Socio>();
        }
    }
}
