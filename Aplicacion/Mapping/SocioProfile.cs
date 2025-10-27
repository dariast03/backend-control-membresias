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
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Usuario != null ? src.Usuario.Email : null))
                .ForMember(dest => dest.Telefono, opt => opt.MapFrom(src => src.Usuario != null ? src.Usuario.Telefono : null))
                .ForMember(dest => dest.FechaRegistro, opt => opt.MapFrom(src => src.Usuario.FechaRegistro))
                .ForMember(dest => dest.FechaVencimiento, opt => opt.MapFrom(src => src.Usuario.Membresias.Where(m => m.Estado == "Activa").Select(m => (DateTime?)m.FechaFin).FirstOrDefault()));

            // SocioCreateDTO → Socio
            CreateMap<SocioCreateDTO, Socio>();
        }
    }
}
