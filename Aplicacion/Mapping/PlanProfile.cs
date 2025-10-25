using Aplicacion.DTOs.Plan;
using AutoMapper;
using Dominio.Entities;

namespace Aplicacion.Mapping
{
    public class PlanProfile : Profile
    {
        public PlanProfile()
        {
            CreateMap<MembresiaPlan, PlanResponseDTO>();
        }
    }
}
