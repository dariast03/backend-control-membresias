using Aplicacion.DTOs.Pago;
using AutoMapper;
using Azure;
using Dominio.Entities;

namespace Aplicacion.Mapping
{
    public class PagoProfile : Profile
    {
        public PagoProfile()
        {
            CreateMap<Pagos, PagoResponseDTO>()
                .ForMember(dest => dest.UsuarioNombre, opt => opt.MapFrom(src => src.Usuario.Nombres));
            CreateMap<PagoCreateDTO, Pagos>();
        }
    }
}
