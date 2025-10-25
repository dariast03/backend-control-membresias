using Aplicacion.DTOs.Notificacion;
using AutoMapper;
using Dominio.Entities;

namespace Aplicacion.Mapping
{
    public class NotificacionProfile : Profile
    {
        public NotificacionProfile()
        {
            CreateMap<Notificaciones, NotificacionResponseDTO>();
        }
    }
}
