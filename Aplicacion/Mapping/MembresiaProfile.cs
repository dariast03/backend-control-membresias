using Aplicacion.DTOs.Membresia;
using AutoMapper;
using Dominio.Entities;

namespace Aplicacion.Mapping
{
    public class MembresiaProfile : Profile
    {
        public MembresiaProfile()
        {
            CreateMap<Membresia, MembresiaResponseDTO>()
                .ForMember(dest => dest.PlanNombre, opt => opt.MapFrom(src => src.Plan.Nombre))
                .ForMember(dest => dest.UsuarioId, opt => opt.MapFrom(src => src.UsuarioId))
                .ForMember(dest => dest.UsuarioNombre, opt => opt.MapFrom(src => src.Usuario.Nombres));


            CreateMap<MembresiaCreateDTO, Membresia>();
        }
    }
}
