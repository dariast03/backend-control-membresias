using Aplicacion.DTOs.Socio;
using AutoMapper;
using Dominio.Entities;
using Dominio.Interfaces;

namespace Aplicacion.UseCases.Socios
{
    public class RegistrarSocioUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RegistrarSocioUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<SocioResponseDTO> Ejecutar(SocioCreateDTO dto)
        {
            var socio = _mapper.Map<Socio>(dto);
            socio.EstadoSocio = "Pendiente";
            socio.FechaAfiliacion = DateTime.UtcNow;

            await _unitOfWork.Socios.AddAsync(socio);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<SocioResponseDTO>(socio);
        }
    }
}
