using Aplicacion.DTOs.Socio;
using AutoMapper;
using Dominio.Interfaces;

namespace Aplicacion.UseCases.Socios
{
    public class ListarSociosUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ListarSociosUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SocioResponseDTO>> Ejecutar()
        {
            var socios = await _unitOfWork.Socios.GetAllAsync();
            return _mapper.Map<IEnumerable<SocioResponseDTO>>(socios);
        }
    }
}
