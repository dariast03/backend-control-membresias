using Aplicacion.DTOs.Socio;
using AutoMapper;
using Dominio.Interfaces;

namespace Aplicacion.UseCases.Socios
{
    public class ObtenerSocioPorIdUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ObtenerSocioPorIdUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<SocioResponseDTO> Ejecutar(Guid socioId)
        {
            var socio = await _unitOfWork.Socios.GetByIdAsync(socioId)
                        ?? throw new Exception("Socio no encontrado.");

            return _mapper.Map<SocioResponseDTO>(socio);
        }
    }
}
