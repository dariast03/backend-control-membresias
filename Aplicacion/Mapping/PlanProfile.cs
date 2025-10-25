using Aplicacion.DTOs.Plan;
using AutoMapper;
using Dominio.Entities;

namespace Aplicacion.Mapping
{
    public class PlanProfile : Profile
    {
        public PlanProfile()
        {
            CreateMap<MembresiaPlan, PlanResponseDTO>()
                .ForMember(dest => dest.DuracionMeses, opt => opt.MapFrom(src => src.Duracion));

            CreateMap<PlanCreateDTO, MembresiaPlan>()
                .ForMember(dest => dest.Duracion, opt => opt.MapFrom(src => src.DuracionMeses));

            CreateMap<PlanUpdateDTO, MembresiaPlan>()
                .ForMember(dest => dest.Duracion, opt => opt.MapFrom(src => src.DuracionMeses));
        }
    }
}
