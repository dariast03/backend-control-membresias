using Aplicacion.DTOs.Membresia;
using AutoMapper;
using Dominio.Interfaces;

namespace Aplicacion.UseCases.Membresias
{
    public class ObtenerMembresiaActualUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ObtenerMembresiaActualUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<MembresiaResponseDTO?> Ejecutar(Guid usuarioId)
        {
            var membresia = await _unitOfWork.Membresia.GetActivaByUsuarioAsync(usuarioId);
            return membresia != null ? _mapper.Map<MembresiaResponseDTO>(membresia) : null;
        }
    }
}
